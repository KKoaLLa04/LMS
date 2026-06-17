namespace LMS.Domain.Entities;

/// <summary>
/// Join entity connecting a Lesson to a SharedResource (many-to-many).
/// Allows the same resource to be referenced by multiple lessons without
/// duplicating the file.
/// </summary>
public class LessonSharedResource : BaseEntity
{
    public Guid LessonId { get; set; }
    public Guid SharedResourceId { get; set; }

    public Lesson Lesson { get; set; } = null!;
    public SharedResource SharedResource { get; set; } = null!;
}
