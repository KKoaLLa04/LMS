using MediatR;
using LMS.Application.DTOs.CourseManagement;
using LMS.Domain.Enums;

namespace LMS.Application.Features.CourseManagement.Commands;

// ─── Section Commands ────────────────────────────────────────────────────────
public record CreateSectionCommand(Guid CourseId, string Title) : IRequest<SectionStructureDto>;
public record UpdateSectionCommand(Guid SectionId, string Title) : IRequest<SectionStructureDto>;
public record DeleteSectionCommand(Guid SectionId) : IRequest<bool>;
public record ReorderSectionsCommand(Guid CourseId, IReadOnlyList<Guid> OrderedSectionIds) : IRequest<bool>;

// ─── Lesson Commands ─────────────────────────────────────────────────────────
public record CreateLessonCommand(
    Guid SectionId, string Title, string Description,
    LessonType Type, ResourceType ContentType,
    string ContentUrl, long ContentSizeBytes, int DurationSeconds, bool IsFree
) : IRequest<LessonStructureDto>;

public record UpdateLessonCommand(
    Guid LessonId, string Title, string Description,
    LessonType Type, ResourceType ContentType,
    string ContentUrl, long ContentSizeBytes, int DurationSeconds, bool IsFree
) : IRequest<LessonStructureDto>;

public record DeleteLessonCommand(Guid LessonId) : IRequest<bool>;
public record ReorderLessonsCommand(Guid SectionId, IReadOnlyList<Guid> OrderedLessonIds) : IRequest<bool>;

// ─── Prerequisite Commands ────────────────────────────────────────────────────
/// <summary>
/// Replaces ALL prerequisite links for a lesson.
/// Idempotent: safe to call multiple times with the same data.
/// </summary>
public record SetLessonPrerequisitesCommand(
    Guid LessonId,
    IReadOnlyList<Guid> PrerequisiteLessonIds
) : IRequest<bool>;

// ─── Versioning Commands ──────────────────────────────────────────────────────
/// <summary>
/// Takes a JSON snapshot of the full course tree and saves it as a new version.
/// Should be called automatically BEFORE any destructive course update.
/// </summary>
public record CreateCourseVersionCommand(
    Guid CourseId,
    Guid CreatedById,
    string ChangeNotes
) : IRequest<CourseVersionDto>;

/// <summary>
/// Restores the course structure (sections + lessons) from a saved snapshot.
/// The current state is snapshotted first so the rollback itself can be undone.
/// </summary>
public record RollbackCourseVersionCommand(
    Guid CourseVersionId,
    Guid ExecutedById
) : IRequest<CourseVersionDto>;

// ─── Shared Resource Commands ─────────────────────────────────────────────────
public record CreateSharedResourceCommand(
    string Name, string Description, string FileUrl,
    ResourceType FileType, long FileSizeBytes,
    string MimeType, string Tags,
    Guid UploadedById
) : IRequest<SharedResourceDto>;

public record UpdateSharedResourceCommand(
    Guid ResourceId, string Name, string Description, string Tags
) : IRequest<SharedResourceDto>;

public record DeleteSharedResourceCommand(Guid ResourceId) : IRequest<bool>;

/// <summary>Replaces all shared-resource links for a lesson.</summary>
public record LinkSharedResourcesToLessonCommand(
    Guid LessonId,
    IReadOnlyList<Guid> SharedResourceIds
) : IRequest<bool>;
