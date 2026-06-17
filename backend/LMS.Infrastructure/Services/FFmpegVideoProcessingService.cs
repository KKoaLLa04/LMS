using System.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Minio;
using Minio.DataModel;
using Minio.DataModel.Args;
using LMS.Application.Common.Interfaces;
using LMS.Application.DTOs;
using LMS.Domain.Entities;
using Hangfire;

namespace LMS.Infrastructure.Services;

public class FFmpegVideoProcessingService : IVideoProcessingService
{
    private readonly IConfiguration _config;
    private readonly ILogger<FFmpegVideoProcessingService> _logger;
    private readonly IBackgroundJobClient _backgroundJobClient;
    private readonly IStorageService _storageService;
    private readonly IServiceScopeFactory _scopeFactory;

    public FFmpegVideoProcessingService(IConfiguration config, ILogger<FFmpegVideoProcessingService> logger,
        IBackgroundJobClient backgroundJobClient, IStorageService storageService, IServiceScopeFactory scopeFactory)
    {
        _config = config;
        _logger = logger;
        _backgroundJobClient = backgroundJobClient;
        _storageService = storageService;
        _scopeFactory = scopeFactory;
    }

    public Task EnqueueProcessingAsync(string objectName, Guid lessonId, CancellationToken ct = default)
    {
        _backgroundJobClient.Enqueue<FFmpegVideoProcessingService>(s => s.ProcessUploadedVideoAsync(objectName, lessonId, CancellationToken.None));
        return Task.CompletedTask;
    }

    // This method will be executed by Hangfire
    public async Task ProcessUploadedVideoAsync(string objectName, Guid lessonId, CancellationToken ct = default)
    {
        var endpoint = _config["Storage:Minio:Endpoint"] ?? _config["Minio:Endpoint"] ?? string.Empty;
        var accessKey = _config["Storage:Minio:AccessKey"] ?? _config["Minio:AccessKey"] ?? string.Empty;
        var secretKey = _config["Storage:Minio:SecretKey"] ?? _config["Minio:SecretKey"] ?? string.Empty;
        var bucket = _config["Storage:Minio:BucketName"] ?? _config["Minio:BucketName"] ?? "lms";

        var client = new MinioClient()
            .WithEndpoint(endpoint)
            .WithCredentials(accessKey, secretKey)
            .Build();

        var tempDir = Path.Combine(Path.GetTempPath(), "lms_hls", lessonId.ToString());
        Directory.CreateDirectory(tempDir);
        var inputFile = Path.Combine(tempDir, "input");

        try
        {
            // Download object to temp file
            using (var fs = File.Create(inputFile))
            {
                await client.GetObjectAsync(new GetObjectArgs().WithBucket(bucket).WithObject(objectName).WithCallbackStream(s => s.CopyTo(fs)), ct);
            }

            // Run ffmpeg to generate HLS variants
            var outputDir = Path.Combine(tempDir, "output");
            Directory.CreateDirectory(outputDir);

            // 360p
            var p360 = Path.Combine(outputDir, "360p"); Directory.CreateDirectory(p360);
            var p720 = Path.Combine(outputDir, "720p"); Directory.CreateDirectory(p720);

            // Run ffmpeg commands
            await RunFfmpegAsync(inputFile, Path.Combine(p360, "index.m3u8"), "-vf scale=-2:360 -c:a aac -ar 48000 -c:v libx264 -crf 23 -preset veryfast -g 48 -hls_time 6 -hls_playlist_type vod", ct);
            await RunFfmpegAsync(inputFile, Path.Combine(p720, "index.m3u8"), "-vf scale=-2:720 -c:a aac -ar 48000 -c:v libx264 -crf 23 -preset veryfast -g 48 -hls_time 6 -hls_playlist_type vod", ct);

            // Create master playlist
            var master = new List<string>
            {
                "#EXTM3U",
                "#EXT-X-VERSION:3",
                "#EXT-X-STREAM-INF:BANDWIDTH=800000,RESOLUTION=640x360",
                "360p/index.m3u8",
                "#EXT-X-STREAM-INF:BANDWIDTH=2000000,RESOLUTION=1280x720",
                "720p/index.m3u8"
            };
            var masterPath = Path.Combine(outputDir, "master.m3u8");
            await File.WriteAllLinesAsync(masterPath, master, ct);

            // Upload output files to storage under hls/{lessonId}/
            var files = Directory.GetFiles(outputDir, "**/*", SearchOption.AllDirectories);
            foreach (var f in files)
            {
                var rel = Path.GetRelativePath(outputDir, f).Replace("\\", "/");
                var objectKey = $"hls/{lessonId}/{rel}";
                using var fs = File.OpenRead(f);
                await _storageService.UploadAsync(fs, objectKey, "application/vnd.apple.mpegurl", ct);
            }

            // Update lesson record with VideoUrl pointing to master playlist
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<LMS.Infrastructure.Persistence.AppDbContext>();
            var lesson = await db.Lessons.FindAsync(new object[] { lessonId }, ct);
            if (lesson != null)
            {
                lesson.VideoUrl = $"/minio/{bucket}/hls/{lessonId}/master.m3u8";
                await db.SaveChangesAsync(ct);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Video processing failed for {Object}", objectName);
            throw;
        }
        finally
        {
            try { Directory.Delete(tempDir, true); } catch { }
        }
    }

    private Task RunFfmpegAsync(string input, string outputPlaylist, string extraArgs, CancellationToken ct)
    {
        var args = $"-y -i \"{input}\" {extraArgs} -hls_segment_filename \"{Path.Combine(Path.GetDirectoryName(outputPlaylist)!, "segment_%03d.ts")}\" \"{outputPlaylist}\"";
        var psi = new ProcessStartInfo("ffmpeg", args)
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        var tcs = new TaskCompletionSource<object?>();
        var p = new Process { StartInfo = psi, EnableRaisingEvents = true };
        p.Exited += (s, e) => tcs.TrySetResult(null);
        p.Start();
        _ = Task.Run(async () => { var err = await p.StandardError.ReadToEndAsync(); if (!string.IsNullOrEmpty(err)) _logger.LogInformation(err); });
        return tcs.Task;
    }
}
