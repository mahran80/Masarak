using Masarak.Application.Interfaces;
using Masarak.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Masarak.Infrastructure.Services;

public enum LegacyAttachmentStorageLayout
{
    Local = 0,
    Azure = 1
}

public enum LegacyAttachmentReconcileStatus
{
    WouldUpdate = 0,
    Updated = 1,
    SkippedAlreadyResolvedOrChanged = 2,
    MissingInStorage = 3,
    RefusedExternalOrigin = 4,
    RefusedInvalidUrl = 5
}

public sealed record LegacyAttachmentReconcileItem(
    int AnswerId,
    LegacyAttachmentReconcileStatus Status);

public sealed record LegacyAttachmentReconcileResult(
    bool Applied,
    int ScannedCount,
    int WouldUpdateCount,
    int UpdatedCount,
    int SkippedCount,
    int MissingCount,
    int RefusedExternalOriginCount,
    int RefusedInvalidUrlCount,
    IReadOnlyList<LegacyAttachmentReconcileItem> Items);

public sealed class LegacyExamAttachmentBackfill
{
    private const string ExamAnswersContainer = "exam-answers";
    private const string LocalPathPrefix = "/uploads/exam-answers/";
    private const string AzurePathPrefix = "/exam-answers/";
    private const string SqlServerBinaryCollation = "Latin1_General_100_BIN2";
    private const int MaxOpaqueNameLength = 255;

    private readonly Context _context;
    private readonly IFileStorageService _fileStorageService;

    public LegacyExamAttachmentBackfill(Context context, IFileStorageService fileStorageService)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _fileStorageService = fileStorageService ?? throw new ArgumentNullException(nameof(fileStorageService));
    }

    public async Task<LegacyAttachmentReconcileResult> ReconcileAsync(
        Uri trustedOrigin,
        LegacyAttachmentStorageLayout storageLayout,
        int? afterAnswerId = null,
        int limit = 100,
        bool apply = false,
        CancellationToken ct = default)
    {
        ValidateTrustedOrigin(trustedOrigin);

        if (!Enum.IsDefined(storageLayout))
            throw new ArgumentOutOfRangeException(nameof(storageLayout));

        if (limit <= 0)
            throw new ArgumentOutOfRangeException(nameof(limit), "Limit must be positive.");

        var query = _context.StudentAnswers
            .AsNoTracking()
            .Where(a => (a.FileBlobName == null || a.FileBlobName == "") && a.FileUrl != null && a.FileUrl != "");

        if (afterAnswerId.HasValue)
            query = query.Where(a => a.AnswerId > afterAnswerId.Value);

        var candidates = await query
            .OrderBy(a => a.AnswerId)
            .Take(limit)
            .Select(a => new { a.AnswerId, FileUrl = a.FileUrl! })
            .ToListAsync(ct);

        var items = new List<LegacyAttachmentReconcileItem>(candidates.Count);
        int wouldUpdateCount = 0;
        int updatedCount = 0;
        int skippedCount = 0;
        int missingCount = 0;
        int refusedExternalOriginCount = 0;
        int refusedInvalidUrlCount = 0;

        bool isSqlServer = _context.Database.IsSqlServer();

        foreach (var candidate in candidates)
        {
            ct.ThrowIfCancellationRequested();

            var parseStatus = TryExtractOpaqueName(
                candidate.FileUrl,
                trustedOrigin,
                storageLayout,
                out var opaqueName);

            if (parseStatus != LegacyAttachmentReconcileStatus.WouldUpdate)
            {
                items.Add(new LegacyAttachmentReconcileItem(candidate.AnswerId, parseStatus));
                if (parseStatus == LegacyAttachmentReconcileStatus.RefusedExternalOrigin)
                    refusedExternalOriginCount++;
                else
                    refusedInvalidUrlCount++;
                continue;
            }

            bool exists;
            try
            {
                await using var stream = await _fileStorageService.OpenReadAsync(
                    opaqueName!,
                    ExamAnswersContainer,
                    ct);
                exists = true;
            }
            catch (FileNotFoundException)
            {
                exists = false;
            }

            if (!exists)
            {
                items.Add(new LegacyAttachmentReconcileItem(
                    candidate.AnswerId,
                    LegacyAttachmentReconcileStatus.MissingInStorage));
                missingCount++;
                continue;
            }

            if (!apply)
            {
                items.Add(new LegacyAttachmentReconcileItem(
                    candidate.AnswerId,
                    LegacyAttachmentReconcileStatus.WouldUpdate));
                wouldUpdateCount++;
                continue;
            }

            int affected = isSqlServer
                ? await _context.StudentAnswers
                    .Where(a =>
                        a.AnswerId == candidate.AnswerId &&
                        (a.FileBlobName == null || a.FileBlobName == "") &&
                        a.FileUrl != null &&
                        EF.Functions.Collate(a.FileUrl, SqlServerBinaryCollation) ==
                        EF.Functions.Collate(candidate.FileUrl, SqlServerBinaryCollation))
                    .ExecuteUpdateAsync(
                        setters => setters.SetProperty(a => a.FileBlobName, opaqueName!),
                        ct)
                : await _context.StudentAnswers
                    .Where(a =>
                        a.AnswerId == candidate.AnswerId &&
                        (a.FileBlobName == null || a.FileBlobName == "") &&
                        a.FileUrl == candidate.FileUrl)
                    .ExecuteUpdateAsync(
                        setters => setters.SetProperty(a => a.FileBlobName, opaqueName!),
                        ct);

            if (affected == 1)
            {
                items.Add(new LegacyAttachmentReconcileItem(
                    candidate.AnswerId,
                    LegacyAttachmentReconcileStatus.Updated));
                updatedCount++;
            }
            else
            {
                items.Add(new LegacyAttachmentReconcileItem(
                    candidate.AnswerId,
                    LegacyAttachmentReconcileStatus.SkippedAlreadyResolvedOrChanged));
                skippedCount++;
            }
        }

        return new LegacyAttachmentReconcileResult(
            Applied: apply,
            ScannedCount: candidates.Count,
            WouldUpdateCount: wouldUpdateCount,
            UpdatedCount: updatedCount,
            SkippedCount: skippedCount,
            MissingCount: missingCount,
            RefusedExternalOriginCount: refusedExternalOriginCount,
            RefusedInvalidUrlCount: refusedInvalidUrlCount,
            Items: items);
    }

    private static void ValidateTrustedOrigin(Uri trustedOrigin)
    {
        ArgumentNullException.ThrowIfNull(trustedOrigin);

        if (!trustedOrigin.IsAbsoluteUri)
            throw new ArgumentException("Trusted origin must be an absolute URI.", nameof(trustedOrigin));

        if (!string.Equals(trustedOrigin.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(trustedOrigin.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("Trusted origin must use HTTP or HTTPS.", nameof(trustedOrigin));
        }

        if (!string.IsNullOrEmpty(trustedOrigin.UserInfo))
            throw new ArgumentException("Trusted origin must not contain credentials.", nameof(trustedOrigin));

        if (!string.IsNullOrEmpty(trustedOrigin.Fragment) ||
            !string.IsNullOrEmpty(trustedOrigin.Query) ||
            trustedOrigin.AbsolutePath != "/")
        {
            throw new ArgumentException(
                "Trusted origin must contain only scheme and authority (no path, query, or fragment).",
                nameof(trustedOrigin));
        }
    }

    private static LegacyAttachmentReconcileStatus TryExtractOpaqueName(
        string fileUrl,
        Uri trustedOrigin,
        LegacyAttachmentStorageLayout storageLayout,
        out string? opaqueName)
    {
        opaqueName = null;

        if (!Uri.TryCreate(fileUrl, UriKind.Absolute, out var candidateUri))
            return LegacyAttachmentReconcileStatus.RefusedInvalidUrl;

        if (!string.Equals(candidateUri.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(candidateUri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
        {
            return LegacyAttachmentReconcileStatus.RefusedInvalidUrl;
        }

        if (!string.IsNullOrEmpty(candidateUri.UserInfo) || !string.IsNullOrEmpty(candidateUri.Fragment))
            return LegacyAttachmentReconcileStatus.RefusedInvalidUrl;

        if (!string.Equals(candidateUri.Scheme, trustedOrigin.Scheme, StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(candidateUri.IdnHost, trustedOrigin.IdnHost, StringComparison.OrdinalIgnoreCase) ||
            candidateUri.Port != trustedOrigin.Port)
        {
            return LegacyAttachmentReconcileStatus.RefusedExternalOrigin;
        }

        if (storageLayout == LegacyAttachmentStorageLayout.Local &&
            !string.IsNullOrEmpty(candidateUri.Query))
        {
            return LegacyAttachmentReconcileStatus.RefusedInvalidUrl;
        }

        var expectedPrefix = storageLayout == LegacyAttachmentStorageLayout.Local
            ? LocalPathPrefix
            : AzurePathPrefix;

        if (!TryExtractRawPath(fileUrl, out var rawPath) ||
            !rawPath.StartsWith(expectedPrefix, StringComparison.Ordinal))
        {
            return LegacyAttachmentReconcileStatus.RefusedInvalidUrl;
        }

        var rawSegment = rawPath[expectedPrefix.Length..];
        if (string.IsNullOrEmpty(rawSegment))
            return LegacyAttachmentReconcileStatus.RefusedInvalidUrl;

        if (rawSegment.Contains('/') ||
            rawSegment.Contains('\\') ||
            rawSegment.Contains("%2f", StringComparison.OrdinalIgnoreCase) ||
            rawSegment.Contains("%5c", StringComparison.OrdinalIgnoreCase) ||
            rawSegment.Contains("%25", StringComparison.OrdinalIgnoreCase))
        {
            return LegacyAttachmentReconcileStatus.RefusedInvalidUrl;
        }

        string decoded;
        try
        {
            decoded = Uri.UnescapeDataString(rawSegment);
        }
        catch (UriFormatException)
        {
            return LegacyAttachmentReconcileStatus.RefusedInvalidUrl;
        }

        if (string.IsNullOrEmpty(decoded) ||
            decoded.Length > MaxOpaqueNameLength ||
            decoded == "." ||
            decoded == ".." ||
            decoded.Contains("..", StringComparison.Ordinal) ||
            decoded.Contains('/') ||
            decoded.Contains('\\'))
        {
            return LegacyAttachmentReconcileStatus.RefusedInvalidUrl;
        }

        if (storageLayout == LegacyAttachmentStorageLayout.Local &&
            (decoded.EndsWith('.') || decoded.EndsWith(' ')))
        {
            return LegacyAttachmentReconcileStatus.RefusedInvalidUrl;
        }

        foreach (var ch in decoded)
        {
            bool isAllowed = storageLayout == LegacyAttachmentStorageLayout.Local
                ? IsAllowedLocalChar(ch)
                : IsAllowedAzureChar(ch);

            if (!isAllowed)
                return LegacyAttachmentReconcileStatus.RefusedInvalidUrl;
        }

        if (!HasGuidProvenancePrefix(decoded))
            return LegacyAttachmentReconcileStatus.RefusedInvalidUrl;

        opaqueName = decoded;
        return LegacyAttachmentReconcileStatus.WouldUpdate;
    }

    private static bool TryExtractRawPath(string fileUrl, out string rawPath)
    {
        rawPath = string.Empty;

        if (string.IsNullOrEmpty(fileUrl) ||
            fileUrl.AsSpan().Trim().Length != fileUrl.Length ||
            fileUrl.Contains('\\'))
        {
            return false;
        }

        int schemeDelimiterIndex = fileUrl.IndexOf("://", StringComparison.Ordinal);
        if (schemeDelimiterIndex <= 0)
            return false;

        var authorityAndPath = fileUrl.AsSpan(schemeDelimiterIndex + 3);
        int delimiterIndex = authorityAndPath.IndexOfAny('/', '?', '#');
        if (delimiterIndex < 0 || authorityAndPath[delimiterIndex] != '/')
            return false;

        var pathSpan = authorityAndPath[delimiterIndex..];
        int queryOrFragmentIndex = pathSpan.IndexOfAny('?', '#');
        if (queryOrFragmentIndex >= 0)
            pathSpan = pathSpan[..queryOrFragmentIndex];

        rawPath = pathSpan.ToString();
        return true;
    }

    private static bool HasGuidProvenancePrefix(string name)
    {
        if (name.Length >= 32 &&
            Guid.TryParseExact(name.AsSpan(0, 32), "N", out _))
        {
            return name.Length == 32 || name[32] == '_' || name[32] == '.';
        }

        if (name.Length >= 36 &&
            Guid.TryParseExact(name.AsSpan(0, 36), "D", out _))
        {
            return name.Length == 36 || name[36] == '_' || name[36] == '.';
        }

        return false;
    }

    private static bool IsAllowedAzureChar(char ch) =>
        (ch >= 'a' && ch <= 'z') ||
        (ch >= 'A' && ch <= 'Z') ||
        (ch >= '0' && ch <= '9') ||
        ch == '-' ||
        ch == '_' ||
        ch == '.';

    private static bool IsAllowedLocalChar(char ch) =>
        IsAllowedAzureChar(ch) ||
        ch == ' ' ||
        (ch >= '\u0600' && ch <= '\u06FF') ||
        (ch >= '\u0750' && ch <= '\u077F') ||
        (ch >= '\u08A0' && ch <= '\u08FF') ||
        (ch >= '\uFB50' && ch <= '\uFDFF') ||
        (ch >= '\uFE70' && ch <= '\uFEFF');
}
