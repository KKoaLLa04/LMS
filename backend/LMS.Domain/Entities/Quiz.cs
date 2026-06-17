using LMS.Domain.Enums;

namespace LMS.Domain.Entities;

public class Quiz : BaseEntity
{
    public Guid LessonId { get; set; }
    public Lesson Lesson { get; set; } = null!;
    public int PassScore { get; set; }
    public int TimeLimitSeconds { get; set; }
    public ICollection<Question> Questions { get; set; } = [];
}
