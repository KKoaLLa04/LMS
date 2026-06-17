namespace LMS.Application.Common.Interfaces;

public interface IStorageService
{
    Task<string> UploadAsync(Stream stream, string fileName, string contentType, CancellationToken ct = default);
    Task DeleteAsync(string fileUrl, CancellationToken ct = default);
    Task<string> GeneratePresignedPutUrlAsync(string objectName, TimeSpan expiry, string contentType = "application/octet-stream", CancellationToken ct = default);
}
