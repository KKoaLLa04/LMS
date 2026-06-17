using MediatR;
using LMS.Application.DTOs.CourseManagement;

namespace LMS.Application.Features.CourseManagement.Queries;

/// <summary>
/// Returns the full course tree: Course → Sections (ordered) → Lessons (ordered).
/// When userId is provided, each lesson's IsLocked and prerequisite completion
/// status are computed from that user's progress records.
/// </summary>
public record GetCourseStructureQuery(Guid CourseId, Guid? UserId = null) : IRequest<CourseStructureDto?>;

/// <summary>
/// Checks whether a specific lesson is unlocked for a user.
/// Returns the full prerequisite breakdown so the UI can explain why it's locked.
/// </summary>
public record CheckLessonUnlockedQuery(Guid UserId, Guid LessonId) : IRequest<LessonUnlockedDto>;

/// <summary>Returns all saved versions for a course, newest first.</summary>
public record GetCourseVersionsQuery(Guid CourseId) : IRequest<IReadOnlyList<CourseVersionDto>>;

/// <summary>Returns the deserialized snapshot for a single version (for preview / rollback UI).</summary>
public record GetCourseVersionDetailQuery(Guid CourseVersionId) : IRequest<CourseVersionDetailDto?>;

/// <summary>Returns the shared resource repository with optional filters.</summary>
public record GetSharedResourcesQuery(
    string? SearchTerm = null,
    string? FileType = null,
    int Page = 1,
    int PageSize = 20
) : IRequest<IReadOnlyList<SharedResourceDto>>;
