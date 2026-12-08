using System.Net;
using System.Text;
using Masarak.Application.Interfaces;
using Masarak.Infrastructure.Persistence;
using Masarak.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Masarak.Tests.ExamLifecycle;

public sealed class LegacyExamAttachmentBackfillSqlTests(ExamLifecycleFixture fixture) : IClassFixture<ExamLifecycleFixture>
{
    private static readonly TimeSpan TestTimeout = TimeSpan.FromSeconds(30);
    private static readonly Uri TrustedOrigin = new("https://cdn.masarak.example:8443");

    [SqlConnectedFact]
    public async Task ReconcileAsync_DryRun_DoesNotWrite_And_RefusesExternalAndMissing()
    {
        using var cts = new CancellationTokenSource(TestTimeout);
        var ct = cts.Token;

        var validBlob = $"{Guid.NewGuid():N}_ملف الإجابة.pdf";
        var missingBlob = $"{Guid.NewGuid():N}_missing.pdf";
        var externalBlob = $"{Guid.NewGuid():N}_external.pdf";

        var (_, validAnswerId, _) = await fixture.SeedLegacyStudentAnswerAttachmentAsync(validBlob);
        var (_, missingAnswerId, _) = await fixture.SeedLegacyStudentAnswerAttachmentAsync(missingBlob);
        var (_, externalAnswerId, _) = await fixture.SeedLegacyStudentAnswerAttachmentAsync(externalBlob);
        var (_, dotPathAnswerId, _) = await fixture.SeedLegacyStudentAnswerAttachmentAsync(validBlob);

        var validUrl = $"https://cdn.masarak.example:8443/uploads/exam-answers/{Uri.EscapeDataString(validBlob)}";
        var missingUrl = $"https://cdn.masarak.example:8443/uploads/exam-answers/{missingBlob}";
        var externalUrl = $"https://evil.example:8443/uploads/exam-answers/{externalBlob}";
        var dotPathUrl = $"https://cdn.masarak.example:8443/old/../uploads/exam-answers/{Uri.EscapeDataString(validBlob)}";

        await SetLegacyUrlOnlyAsync(validAnswerId, validUrl, ct);
        await SetLegacyUrlOnlyAsync(missingAnswerId, missingUrl, ct);
        await SetLegacyUrlOnlyAsync(externalAnswerId, externalUrl, ct);
        await SetLegacyUrlOnlyAsync(dotPathAnswerId, dotPathUrl, ct);

        fixture.FileStorageMock.Reset();
        fixture.FileStorageMock
            .Setup(s => s.OpenReadAsync(validBlob, "exam-answers", It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => new MemoryStream(Encoding.UTF8.GetBytes("ok")));
        fixture.FileStorageMock
            .Setup(s => s.OpenReadAsync(missingBlob, "exam-answers", It.IsAny<CancellationToken>()))
            .ThrowsAsync(new FileNotFoundException("Not found"));

        using var scope = fixture.CreateServiceScope();
        var db = scope.ServiceProvider.GetRequiredService<Context>();
        var storage = scope.ServiceProvider.GetRequiredService<IFileStorageService>();
        var backfill = new LegacyExamAttachmentBackfill(db, storage);

        var minId = Math.Min(Math.Min(validAnswerId, missingAnswerId), Math.Min(externalAnswerId, dotPathAnswerId)) - 1;
        var result = await backfill.ReconcileAsync(
            TrustedOrigin,
            LegacyAttachmentStorageLayout.Local,
            afterAnswerId: minId,
            limit: 50,
            apply: false,
            ct: ct);

        Assert.False(result.Applied);
        Assert.Contains(result.Items, i => i.AnswerId == validAnswerId && i.Status == LegacyAttachmentReconcileStatus.WouldUpdate);
        Assert.Contains(result.Items, i => i.AnswerId == missingAnswerId && i.Status == LegacyAttachmentReconcileStatus.MissingInStorage);
        Assert.Contains(result.Items, i => i.AnswerId == externalAnswerId && i.Status == LegacyAttachmentReconcileStatus.RefusedExternalOrigin);
        Assert.Contains(result.Items, i => i.AnswerId == dotPathAnswerId && i.Status == LegacyAttachmentReconcileStatus.RefusedInvalidUrl);

        fixture.FileStorageMock.Verify(
            s => s.OpenReadAsync(validBlob, "exam-answers", It.IsAny<CancellationToken>()),
            Times.Once);
        fixture.FileStorageMock.Verify(
            s => s.OpenReadAsync(externalBlob, "exam-answers", It.IsAny<CancellationToken>()),
            Times.Never);

        using var verifyScope = fixture.CreateServiceScope();
        var verifyDb = verifyScope.ServiceProvider.GetRequiredService<Context>();
        var validRow = await verifyDb.StudentAnswers.AsNoTracking().SingleAsync(a => a.AnswerId == validAnswerId, ct);
        Assert.Null(validRow.FileBlobName);
        Assert.Equal(validUrl, validRow.FileUrl);
    }

    [SqlConnectedFact]
    public async Task ReconcileAsync_Apply_UpdatesVerifiedKey_AllowsTeacherDownload_And_RepeatIsZero()
    {
        using var cts = new CancellationTokenSource(TestTimeout);
        var ct = cts.Token;

        var azureBlob = $"{Guid.NewGuid():N}.pdf";
        var (studentExamId, answerId, _) = await fixture.SeedLegacyStudentAnswerAttachmentAsync(azureBlob);
        var legacySignedUrl = $"https://cdn.masarak.example:8443/exam-answers/{azureBlob}?sv=2023-01-01&sig=inert";

        await SetLegacyUrlOnlyAsync(answerId, legacySignedUrl, ct);

        fixture.FileStorageMock.Reset();
        fixture.FileStorageMock
            .Setup(s => s.OpenReadAsync(azureBlob, "exam-answers", It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => new MemoryStream(Encoding.UTF8.GetBytes("legacy-pdf-bytes")));

        using (var scope = fixture.CreateServiceScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<Context>();
            var storage = scope.ServiceProvider.GetRequiredService<IFileStorageService>();
            var backfill = new LegacyExamAttachmentBackfill(db, storage);

            var applyResult = await backfill.ReconcileAsync(
                TrustedOrigin,
                LegacyAttachmentStorageLayout.Azure,
                afterAnswerId: answerId - 1,
                limit: 10,
                apply: true,
                ct: ct);

            Assert.True(applyResult.Applied);
            Assert.Equal(1, applyResult.UpdatedCount);
            Assert.Contains(applyResult.Items, i => i.AnswerId == answerId && i.Status == LegacyAttachmentReconcileStatus.Updated);
        }

        using (var verifyScope = fixture.CreateServiceScope())
        {
            var verifyDb = verifyScope.ServiceProvider.GetRequiredService<Context>();
            var updated = await verifyDb.StudentAnswers.AsNoTracking().SingleAsync(a => a.AnswerId == answerId, ct);
            Assert.Equal(azureBlob, updated.FileBlobName);
            Assert.Equal(legacySignedUrl, updated.FileUrl);
        }

        using var teacherClient = fixture.CreateAuthorizedTeacherClient();
        using var downloadResponse = await teacherClient.GetAsync(
            $"api/teacher/assessment/student-exams/{studentExamId}/answers/{answerId}/attachment",
            ct);
        Assert.Equal(HttpStatusCode.OK, downloadResponse.StatusCode);
        var downloadedBytes = await downloadResponse.Content.ReadAsByteArrayAsync(ct);
        Assert.Equal("legacy-pdf-bytes"u8.ToArray(), downloadedBytes);

        using var anonClient = fixture.CreateAnonymousClient();
        using var anonResponse = await anonClient.GetAsync(
            $"api/teacher/assessment/student-exams/{studentExamId}/answers/{answerId}/attachment",
            ct);
        Assert.Equal(HttpStatusCode.Unauthorized, anonResponse.StatusCode);

        using (var repeatScope = fixture.CreateServiceScope())
        {
            var db = repeatScope.ServiceProvider.GetRequiredService<Context>();
            var storage = repeatScope.ServiceProvider.GetRequiredService<IFileStorageService>();
            var backfill = new LegacyExamAttachmentBackfill(db, storage);

            var repeatResult = await backfill.ReconcileAsync(
                TrustedOrigin,
                LegacyAttachmentStorageLayout.Azure,
                afterAnswerId: answerId - 1,
                limit: 10,
                apply: true,
                ct: ct);

            Assert.Equal(0, repeatResult.UpdatedCount);
        }
    }

    private async Task SetLegacyUrlOnlyAsync(int answerId, string fileUrl, CancellationToken ct)
    {
        using var scope = fixture.CreateServiceScope();
        var db = scope.ServiceProvider.GetRequiredService<Context>();
        await db.StudentAnswers
            .Where(a => a.AnswerId == answerId)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(a => a.FileBlobName, (string?)null)
                    .SetProperty(a => a.FileUrl, fileUrl),
                ct);
    }
}
