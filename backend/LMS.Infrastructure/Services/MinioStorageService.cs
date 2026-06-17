using Minio;
using Minio.DataModel.Args;
using Minio.Exceptions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using LMS.Application.Common.Interfaces;

namespace LMS.Infrastructure.Services;

public class MinioStorageService : IStorageService
{
    private readonly IMinioClient _client;
    private readonly string _bucket;
    private readonly ILogger<MinioStorageService> _logger;

    public MinioStorageService(IConfiguration config, ILogger<MinioStorageService> logger)
    {
        var endpoint = config["Storage:Minio:Endpoint"] ?? config["Minio:Endpoint"] ?? config["Storage:Endpoint"] ?? string.Empty;
        var accessKey = config["Storage:Minio:AccessKey"] ?? config["Minio:AccessKey"] ?? config["Storage:AccessKey"] ?? string.Empty;
        var secretKey = config["Storage:Minio:SecretKey"] ?? config["Minio:SecretKey"] ?? config["Storage:SecretKey"] ?? string.Empty;
        _bucket = config["Storage:Minio:BucketName"] ?? config["Minio:BucketName"] ?? config["Storage:BucketName"] ?? "lms";
        _logger = logger;

        _client = new MinioClient()
            .WithEndpoint(endpoint)
            .WithCredentials(accessKey, secretKey)
            .Build();
    }

    public async Task<string> UploadAsync(Stream stream, string fileName, string contentType, CancellationToken ct = default)
    {
        // Ensure bucket exists
        try
        {
            bool found = await _client.BucketExistsAsync(new BucketExistsArgs().WithBucket(_bucket), ct);
            if (!found)
            {
                await _client.MakeBucketAsync(new MakeBucketArgs().WithBucket(_bucket), ct);
            }

            stream.Seek(0, SeekOrigin.Begin);
            await _client.PutObjectAsync(new PutObjectArgs()
                .WithBucket(_bucket)
                .WithObject(fileName)
                .WithStreamData(stream)
                .WithObjectSize(stream.Length)
                .WithContentType(contentType), ct);

            // Return object URL (public URL assumes path-style)
            return $"/minio/{_bucket}/{fileName}";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "MinIO upload failed");
            throw;
        }
    }

    public async Task DeleteAsync(string fileUrl, CancellationToken ct = default)
    {
        try
        {
            // Expect fileUrl to be object name or full path - try to extract object
            var objectName = Path.GetFileName(fileUrl);
            await _client.RemoveObjectAsync(new RemoveObjectArgs().WithBucket(_bucket).WithObject(objectName), ct);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to delete object {Url}", fileUrl);
        }
    }

    public async Task<string> GeneratePresignedPutUrlAsync(string objectName, TimeSpan expiry, string contentType = "application/octet-stream", CancellationToken ct = default)
    {
        try
        {
            var args = new PresignedPutObjectArgs()
                .WithBucket(_bucket)
                .WithObject(objectName)
                .WithExpiry((int)expiry.TotalSeconds);

            var url = await _client.PresignedPutObjectAsync(args);
            return url;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate presigned URL for {Object}", objectName);
            throw;
        }
    }
}
