using LMS.Domain.Enums;

namespace LMS.Domain.Entities;

public class Question : BaseEntity
{
    public Guid QuizId { get; set; }
    public Quiz Quiz { get; set; } = null!;
    public string Content { get; set; } = string.Empty;
    public QuestionType Type { get; set; } = QuestionType.SingleChoice;
    public int OrderIndex { get; set; }
    public ICollection<Answer> Answers { get; set; } = [];
}
