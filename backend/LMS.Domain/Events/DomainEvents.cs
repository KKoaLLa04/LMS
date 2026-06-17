namespace LMS.Domain.Events;

public abstract class DomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}

public class UserRegisteredEvent(Guid userId) : DomainEvent
{
    public Guid UserId { get; } = userId;
}

public class CoursePublishedEvent(Guid courseId) : DomainEvent
{
    public Guid CourseId { get; } = courseId;
}

public class EnrollmentCreatedEvent(Guid enrollmentId) : DomainEvent
{
    public Guid EnrollmentId { get; } = enrollmentId;
}
