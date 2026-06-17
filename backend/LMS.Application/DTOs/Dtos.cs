using LMS.Domain.Enums;

namespace LMS.Application.DTOs;

public record UserDto(Guid Id, string FullName, string Email, UserRole Role);
public record CourseDto(Guid Id, string Title, string Description, string ThumbnailUrl, decimal Price, bool IsPublished, Guid InstructorId);
public record LessonDto(Guid Id, string Title, LessonType Type, int DurationSeconds, int Order);
public record EnrollmentDto(Guid Id, Guid UserId, Guid CourseId, EnrollmentStatus Status, DateTime EnrolledAt);
