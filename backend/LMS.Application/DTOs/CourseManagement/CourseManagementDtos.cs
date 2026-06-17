using LMS.Domain.Enums;

namespace LMS.Application.DTOs.CourseManagement;

// ─────────────────────────────────────────────────────────────────────────────
// Course structure (read)
// ─────────────────────────────────────────────────────────────────────────────

/// <summary>Full course tree returned by the Course Structure Builder.</summary>
public record CourseStructureDto(
    Guid Id,
    string Title,
    string Description,
    string ThumbnailUrl,
    decimal Price,
    CourseStatus Status,
    CourseLevel Level,
    int TotalSections,
    int TotalLessons,
    IReadOnlyList<SectionStructureDto> Sections
);

public record SectionStructureDto(
    Guid Id,
    string Title,
    int OrderIndex,
    int LessonCount,
    IReadOnlyList<LessonStructureDto> Lessons
);

public record LessonStructureDto(
    Guid Id,
    string Title,
    string Description,
    LessonType Type,
    ResourceType ContentType,
    string ContentUrl,
    long ContentSizeBytes,
    int DurationSeconds,
    int OrderIndex,
    bool IsFree,
    bool IsLocked,                          // computed: has unmet prerequisites
    IReadOnlyList<PrerequisiteDto> Prerequisites,
    IReadOnlyList<SharedResourceSummaryDto> SharedResources
);

public record PrerequisiteDto(
    Guid PrerequisiteId,          // LessonPrerequisite row Id
    Guid PrerequisiteLessonId,
    string PrerequisiteLessonTitle,
    bool IsCompleted              // computed per-user (null when no userId supplied)
);

// ─────────────────────────────────────────────────────────────────────────────
// Section CRUD
// ─────────────────────────────────────────────────────────────────────────────

public record CreateSectionRequest(
    Guid CourseId,
    string Title
);

public record UpdateSectionRequest(
    string Title
);

// ─────────────────────────────────────────────────────────────────────────────
// Lesson CRUD
// ─────────────────────────────────────────────────────────────────────────────

public record CreateLessonRequest(
    Guid SectionId,
    string Title,
    string Description,
    LessonType Type,
    ResourceType ContentType,
    string ContentUrl,
    long ContentSizeBytes,
    int DurationSeconds,
    bool IsFree
);

public record UpdateLessonRequest(
    string Title,
    string Description,
    LessonType Type,
    ResourceType ContentType,
    string ContentUrl,
    long ContentSizeBytes,
    int DurationSeconds,
    bool IsFree
);

// ─────────────────────────────────────────────────────────────────────────────
// Reordering
// ─────────────────────────────────────────────────────────────────────────────

/// <summary>
/// Sends a new ordered list of section IDs.
/// The server reassigns OrderIndex = position (0-based) for each.
/// </summary>
public record ReorderSectionsRequest(
    Guid CourseId,
    IReadOnlyList<Guid> OrderedSectionIds
);

/// <summary>
/// Sends a new ordered list of lesson IDs within a section.
/// </summary>
public record ReorderLessonsRequest(
    Guid SectionId,
    IReadOnlyList<Guid> OrderedLessonIds
);

// ─────────────────────────────────────────────────────────────────────────────
// Prerequisites
// ─────────────────────────────────────────────────────────────────────────────

/// <summary>
/// Replaces all prerequisites for a lesson with the supplied list.
/// Send an empty list to remove all prerequisites.
/// </summary>
public record SetPrerequisitesRequest(
    IReadOnlyList<Guid> PrerequisiteLessonIds
);

public record LessonUnlockedDto(
    Guid LessonId,
    bool IsUnlocked,
    IReadOnlyList<UnmetPrerequisiteDto> UnmetPrerequisites
);

public record UnmetPrerequisiteDto(
    Guid LessonId,
    string LessonTitle
);

// ─────────────────────────────────────────────────────────────────────────────
// Versioning
// ─────────────────────────────────────────────────────────────────────────────

public record CreateVersionRequest(
    string ChangeNotes
);

public record CourseVersionDto(
    Guid Id,
    Guid CourseId,
    int VersionNumber,
    string ChangeNotes,
    string CreatedByName,
    DateTime CreatedAt
);

/// <summary>Full snapshot returned when previewing or rolling back a version.</summary>
public record CourseVersionDetailDto(
    Guid Id,
    Guid CourseId,
    int VersionNumber,
    string ChangeNotes,
    string CreatedByName,
    DateTime CreatedAt,
    CourseStructureDto Snapshot        // deserialized from the JSON blob
);

// ─────────────────────────────────────────────────────────────────────────────
// Shared Resources
// ─────────────────────────────────────────────────────────────────────────────

public record SharedResourceDto(
    Guid Id,
    string Name,
    string Description,
    string FileUrl,
    ResourceType FileType,
    long FileSizeBytes,
    string MimeType,
    string Tags,
    string UploadedByName,
    DateTime CreatedAt
);

public record SharedResourceSummaryDto(
    Guid Id,
    string Name,
    ResourceType FileType,
    string FileUrl
);

public record CreateSharedResourceRequest(
    string Name,
    string Description,
    string FileUrl,
    ResourceType FileType,
    long FileSizeBytes,
    string MimeType,
    string Tags
);

public record UpdateSharedResourceRequest(
    string Name,
    string Description,
    string Tags
);

/// <summary>Attach / detach shared resources from a lesson.</summary>
public record LinkSharedResourcesRequest(
    IReadOnlyList<Guid> SharedResourceIds
);
