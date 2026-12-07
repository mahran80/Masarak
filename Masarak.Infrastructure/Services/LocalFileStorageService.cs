using Masarak.Application.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace Masarak.Infrastructure.Services
{
    /// <summary>
    /// Local file system implementation of IFileStorageService for development.
    /// In production, this should be replaced with AzureBlobStorageService.
    /// </summary>
    public class LocalFileStorageService : IFileStorageService
    {
        private readonly IWebHostEnvironment _env;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public LocalFileStorageService(IWebHostEnvironment env, IHttpContextAccessor httpContextAccessor)
        {
            _env = env;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<(string BlobName, string PublicUrl)> UploadAsync(Stream content, string fileName, string containerName, CancellationToken ct = default)
        {
            // Create a unique filename
            var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(fileName)}";
            
            // Determine the upload directory (e.g., wwwroot/uploads/{containerName})
            var uploadPath = Path.Combine(_env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "uploads", containerName);
            
            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }

            var filePath = Path.Combine(uploadPath, uniqueFileName);

            // Save the file
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await content.CopyToAsync(fileStream, ct);
            }

            // Generate the local public URL (assuming static files are served)
            var request = _httpContextAccessor.HttpContext?.Request;
            var baseUrl = request != null ? $"{request.Scheme}://{request.Host}" : "http://localhost:5000"; // fallback
            
            var publicUrl = $"{baseUrl}/uploads/{containerName}/{uniqueFileName}";

            return (uniqueFileName, publicUrl);
        }

        public Task<string> GenerateSignedDownloadUrlAsync(string blobName, string containerName, TimeSpan expiry, CancellationToken ct = default)
        {
            // For local dev, just return the public URL since we aren't enforcing SAS tokens locally
            var request = _httpContextAccessor.HttpContext?.Request;
            var baseUrl = request != null ? $"{request.Scheme}://{request.Host}" : "http://localhost:5000";
            
            return Task.FromResult($"{baseUrl}/uploads/{containerName}/{blobName}");
        }

        public Task<Stream> OpenReadAsync(string blobName, string containerName, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();

            if (!IsSafeOpaqueName(blobName))
                throw new ArgumentException("Invalid blob name.", nameof(blobName));

            if (!IsSafeOpaqueName(containerName))
                throw new ArgumentException("Invalid container name.", nameof(containerName));

            var uploadsRoot = Path.GetFullPath(
                Path.Combine(_env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "uploads"));
            var containerPath = Path.GetFullPath(Path.Combine(uploadsRoot, containerName));

            if (!containerPath.StartsWith(EnsureTrailingSeparator(uploadsRoot), StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Invalid container path.", nameof(containerName));

            var filePath = Path.GetFullPath(Path.Combine(containerPath, blobName));
            if (!filePath.StartsWith(EnsureTrailingSeparator(containerPath), StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Invalid blob path.", nameof(blobName));

            if (!Directory.Exists(containerPath))
                throw new FileNotFoundException($"Blob {blobName} not found in container {containerName}.");

            var dirInfo = new DirectoryInfo(containerPath);
            if (dirInfo.LinkTarget != null || dirInfo.Attributes.HasFlag(FileAttributes.ReparsePoint))
                throw new UnauthorizedAccessException("Storage container alias is not allowed.");

            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Blob {blobName} not found in container {containerName}.");

            var fileInfo = new FileInfo(filePath);
            if (fileInfo.LinkTarget != null || fileInfo.Attributes.HasFlag(FileAttributes.ReparsePoint))
                throw new UnauthorizedAccessException("Storage file alias is not allowed.");

            Stream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize: 4096, useAsync: true);
            return Task.FromResult(stream);
        }

        private static bool IsSafeOpaqueName(string? value)
        {
            if (string.IsNullOrWhiteSpace(value) || value is "." or "..")
                return false;

            if (value.Contains('\0') ||
                value.Contains('/') ||
                value.Contains('\\') ||
                value.Contains(':'))
                return false;

            if (value.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                return false;

            return string.Equals(Path.GetFileName(value), value, StringComparison.Ordinal);
        }

        private static string EnsureTrailingSeparator(string path)
            => path.EndsWith(Path.DirectorySeparatorChar) ? path : path + Path.DirectorySeparatorChar;

        public Task DeleteAsync(string blobName, string containerName, CancellationToken ct = default)
        {
            var filePath = Path.Combine(_env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "uploads", containerName, blobName);
            
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
            
            return Task.CompletedTask;
        }
    }
}
