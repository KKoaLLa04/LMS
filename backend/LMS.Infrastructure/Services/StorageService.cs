using LMS.Application.Common.Interfaces;

namespace LMS.Infrastructure.Services;

// Placeholder — wire up S3/Azure Blob in production
public class StorageService : IStorageService
{
    public Task<string> UploadAsync(Stream stream, string fileName, string contentType, CancellationToken ct = default)
    {
        // TODO: implement file upload provider
        return Task.FromResult(string.Empty);
    }

    public Task DeleteAsync(string fileUrl, CancellationToken ct = default) => Task.CompletedTask;

    public Task<string> GeneratePresignedPutUrlAsync(string objectName, TimeSpan expiry, string contentType = "application/octet-stream", CancellationToken ct = default)
    {
        // TODO: implement presigned URL generation for S3/MinIO
        return Task.FromResult(string.Empty);
    }
}
