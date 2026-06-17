namespace LMS.Domain.Entities;

public class LessonProgress : BaseEntity
{
    public Guid EnrollmentId { get; set; }
    public Enrollment Enrollment { get; set; } = null!;
    public Guid LessonId { get; set; }
    public Lesson Lesson { get; set; } = null!;
    public bool IsCompleted { get; set; } = false;
    public int WatchedSeconds { get; set; }
    public DateTime? CompletedAt { get; set; }
}
