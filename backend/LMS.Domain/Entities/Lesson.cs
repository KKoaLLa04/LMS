using LMS.Domain.Enums;

namespace LMS.Domain.Entities;

public class Lesson : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public LessonType Type { get; set; } = LessonType.Video;

    /// <summary>Legacy video URL kept for backwards compat; prefer ContentUrl.</summary>
    public string VideoUrl { get; set; } = string.Empty;

    /// <summary>Primary content URL for any content type (video, PDF, SCORM, etc.).</summary>
    public string ContentUrl { get; set; } = string.Empty;

    public ResourceType ContentType { get; set; } = ResourceType.Video;
    public long ContentSizeBytes { get; set; }

    public int DurationSeconds { get; set; }
    public int OrderIndex { get; set; }
    public bool IsFree { get; set; }
    public Guid SectionId { get; set; }
    public Section Section { get; set; } = null!;
    public ICollection<Attachment> Attachments { get; set; } = [];
    public Quiz? Quiz { get; set; }

    /// <summary>Prerequisites: lessons that must be completed before this one unlocks.</summary>
    public ICollection<LessonPrerequisite> Prerequisites { get; set; } = [];

    /// <summary>Reverse: other lessons that list this lesson as a prerequisite.</summary>
    public ICollection<LessonPrerequisite> DependentLessons { get; set; } = [];

    /// <summary>Shared resources attached to this lesson.</summary>
    public ICollection<LessonSharedResource> SharedResources { get; set; } = [];
}
