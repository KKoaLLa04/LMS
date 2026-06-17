namespace LMS.Domain.Entities;

public class QuizAttempt : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public Guid QuizId { get; set; }
    public Quiz Quiz { get; set; } = null!;
    public decimal Score { get; set; }
    public DateTime? PassedAt { get; set; }
    public string Answers { get; set; } = string.Empty;
}
