using LMS.Domain.Enums;

namespace LMS.Domain.Entities;

/// <summary>
/// A globally reusable file asset (PDF, video, slide deck, SCORM/xAPI package).
/// Instructors upload once and reference the same resource across many lessons,
/// eliminating duplicate storage.
/// </summary>
public class SharedResource : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string FileUrl { get; set; } = string.Empty;
    public ResourceType FileType { get; set; } = ResourceType.Other;
    public long FileSizeBytes { get; set; }
    public string MimeType { get; set; } = string.Empty;

    /// <summary>Comma-separated tags for search/filter (e.g. "react,frontend,2024").</summary>
    public string Tags { get; set; } = string.Empty;

    public Guid UploadedById { get; set; }
    public User UploadedBy { get; set; } = null!;

    public ICollection<LessonSharedResource> LessonLinks { get; set; } = [];
}
