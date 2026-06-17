namespace LMS.Domain.Entities;

/// <summary>
/// An immutable JSON snapshot of a course's full structure (sections + lessons)
/// taken before every significant update. Enables rollback to any prior state.
/// </summary>
public class CourseVersion : BaseEntity
{
    public Guid CourseId { get; set; }

    /// <summary>
    /// Monotonically increasing version number scoped to the course.
    /// Version 1 is the first saved snapshot, version N is the latest.
    /// </summary>
    public int VersionNumber { get; set; }

    /// <summary>
    /// Full JSON serialization of the course tree at the moment of snapshot.
    /// Schema: { title, description, sections: [{ title, orderIndex, lessons: [...] }] }
    /// </summary>
    public string Snapshot { get; set; } = string.Empty;

    /// <summary>Human-readable summary of what changed in this version.</summary>
    public string ChangeNotes { get; set; } = string.Empty;

    public Guid CreatedById { get; set; }
    public User CreatedBy { get; set; } = null!;
    public Course Course { get; set; } = null!;
}
