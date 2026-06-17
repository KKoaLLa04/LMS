using LMS.Domain.Enums;

namespace LMS.Domain.Entities;

public class LiveSession : BaseEntity
{
    public Guid CourseId { get; set; }
    public Course Course { get; set; } = null!;
    public string Title { get; set; } = string.Empty;
    public DateTime ScheduledAt { get; set; }
    public int DurationMinutes { get; set; }
    public string JitsiRoomId { get; set; } = string.Empty;
    public LiveSessionStatus Status { get; set; } = LiveSessionStatus.Scheduled;
}
