namespace LMS.Application.Common.Interfaces;

public interface IVideoProcessingService
{
    // Enqueue processing job that will download original object and transcode to HLS.
    Task EnqueueProcessingAsync(string objectName, Guid lessonId, CancellationToken ct = default);
}
