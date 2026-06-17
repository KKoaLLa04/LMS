namespace LMS.Domain.Entities;

/// <summary>
/// Represents a prerequisite relationship between two lessons.
/// A learner must complete <see cref="PrerequisiteLesson"/> before
/// the system unlocks <see cref="Lesson"/>.
/// Multiple rows with the same LessonId form an AND-list:
/// ALL prerequisites must be satisfied.
/// </summary>
public class LessonPrerequisite : BaseEntity
{
    /// <summary>The lesson that is locked until the prerequisite is met.</summary>
    public Guid LessonId { get; set; }

    /// <summary>The lesson that must be completed first.</summary>
    public Guid PrerequisiteLessonId { get; set; }

    public Lesson Lesson { get; set; } = null!;
    public Lesson PrerequisiteLesson { get; set; } = null!;
}
