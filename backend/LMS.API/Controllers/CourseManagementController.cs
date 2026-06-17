using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LMS.API.Controllers;
using LMS.Application.DTOs.CourseManagement;
using LMS.Application.Features.CourseManagement.Commands;
using LMS.Application.Features.CourseManagement.Queries;
using System.Security.Claims;

namespace LMS.API.Controllers;

/// <summary>
/// Manages the full course authoring lifecycle:
///   - Course tree: sections (modules) and lessons (CRUD + reordering)
///   - Prerequisite / unlock conditions per lesson
///   - Content versioning with rollback
///   - Shared resource repository
///
/// Authorization: Instructors may only modify their own courses.
///                Admins can modify any course.
/// </summary>
[Authorize]
[Route("api/course-management")]
public class CourseManagementController : BaseApiController
{
    // ─── Helpers ─────────────────────────────────────────────────────────────

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("User not authenticated."));

    // =========================================================================
    // COURSE STRUCTURE
    // =========================================================================

    /// <summary>
    /// Returns the full course tree: Course → Sections → Lessons.
    /// When called by an authenticated student, locked-lesson status is computed
    /// from their progress. Instructors/Admins see the structure without locking.
    /// </summary>
    [HttpGet("courses/{courseId:guid}/structure")]
    [AllowAnonymous] // public preview; lock state requires auth (userId passed if available)
    public async Task<IActionResult> GetCourseStructure(Guid courseId)
    {
        Guid? userId = User.Identity?.IsAuthenticated == true ? CurrentUserId : null;
        var result = await Mediator.Send(new GetCourseStructureQuery(courseId, userId));
        return result is null ? NotFound($"Course {courseId} not found.") : Ok(result);
    }

    // =========================================================================
    // SECTIONS (MODULES)
    // =========================================================================

    /// <summary>Creates a new section (module/chapter) for a course.</summary>
    [HttpPost("courses/{courseId:guid}/sections")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> CreateSection(Guid courseId, [FromBody] CreateSectionRequest req)
    {
        var result = await Mediator.Send(new CreateSectionCommand(courseId, req.Title));
        return CreatedAtAction(nameof(GetCourseStructure), new { courseId }, result);
    }

    /// <summary>Updates a section's title.</summary>
    [HttpPut("sections/{sectionId:guid}")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> UpdateSection(Guid sectionId, [FromBody] UpdateSectionRequest req)
    {
        var result = await Mediator.Send(new UpdateSectionCommand(sectionId, req.Title));
        return Ok(result);
    }

    /// <summary>Soft-deletes a section and all its lessons.</summary>
    [HttpDelete("sections/{sectionId:guid}")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> DeleteSection(Guid sectionId)
    {
        await Mediator.Send(new DeleteSectionCommand(sectionId));
        return NoContent();
    }

    /// <summary>
    /// Reorders all sections within a course.
    /// Send the complete ordered list of section IDs — the server assigns
    /// OrderIndex = position (0-based).
    /// </summary>
    [HttpPut("courses/{courseId:guid}/sections/reorder")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> ReorderSections(Guid courseId, [FromBody] ReorderSectionsRequest req)
    {
        if (req.CourseId != courseId)
            return BadRequest("courseId in path must match courseId in body.");

        await Mediator.Send(new ReorderSectionsCommand(courseId, req.OrderedSectionIds));
        return NoContent();
    }

    // =========================================================================
    // LESSONS
    // =========================================================================

    /// <summary>Creates a new lesson inside a section.</summary>
    [HttpPost("sections/{sectionId:guid}/lessons")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> CreateLesson(Guid sectionId, [FromBody] CreateLessonRequest req)
    {
        if (req.SectionId != sectionId)
            return BadRequest("sectionId in path must match sectionId in body.");

        var result = await Mediator.Send(new CreateLessonCommand(
            sectionId, req.Title, req.Description,
            req.Type, req.ContentType,
            req.ContentUrl, req.ContentSizeBytes,
            req.DurationSeconds, req.IsFree
        ));
        return StatusCode(201, result);
    }

    /// <summary>Updates lesson metadata and content info.</summary>
    [HttpPut("lessons/{lessonId:guid}")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> UpdateLesson(Guid lessonId, [FromBody] UpdateLessonRequest req)
    {
        var result = await Mediator.Send(new UpdateLessonCommand(
            lessonId, req.Title, req.Description,
            req.Type, req.ContentType,
            req.ContentUrl, req.ContentSizeBytes,
            req.DurationSeconds, req.IsFree
        ));
        return Ok(result);
    }

    /// <summary>Soft-deletes a lesson.</summary>
    [HttpDelete("lessons/{lessonId:guid}")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> DeleteLesson(Guid lessonId)
    {
        await Mediator.Send(new DeleteLessonCommand(lessonId));
        return NoContent();
    }

    /// <summary>
    /// Reorders all lessons within a section.
    /// Send the complete ordered list of lesson IDs.
    /// </summary>
    [HttpPut("sections/{sectionId:guid}/lessons/reorder")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> ReorderLessons(Guid sectionId, [FromBody] ReorderLessonsRequest req)
    {
        if (req.SectionId != sectionId)
            return BadRequest("sectionId in path must match sectionId in body.");

        await Mediator.Send(new ReorderLessonsCommand(sectionId, req.OrderedLessonIds));
        return NoContent();
    }

    // =========================================================================
    // PREREQUISITES
    // =========================================================================

    /// <summary>
    /// Replaces all prerequisite conditions for a lesson.
    /// Send an empty list to remove all prerequisites (unlock the lesson freely).
    /// </summary>
    [HttpPut("lessons/{lessonId:guid}/prerequisites")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> SetPrerequisites(Guid lessonId, [FromBody] SetPrerequisitesRequest req)
    {
        await Mediator.Send(new SetLessonPrerequisitesCommand(lessonId, req.PrerequisiteLessonIds));
        return NoContent();
    }

    /// <summary>
    /// Checks whether a lesson is currently unlocked for the authenticated user.
    /// Returns the list of unmet prerequisites when locked.
    /// </summary>
    [HttpGet("lessons/{lessonId:guid}/unlock-status")]
    public async Task<IActionResult> CheckUnlockStatus(Guid lessonId)
    {
        var result = await Mediator.Send(new CheckLessonUnlockedQuery(CurrentUserId, lessonId));
        return Ok(result);
    }

    // =========================================================================
    // VERSIONING
    // =========================================================================

    /// <summary>Lists all saved versions for a course, newest first.</summary>
    [HttpGet("courses/{courseId:guid}/versions")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> GetVersions(Guid courseId)
    {
        var result = await Mediator.Send(new GetCourseVersionsQuery(courseId));
        return Ok(result);
    }

    /// <summary>Returns the deserialized structure snapshot for a specific version.</summary>
    [HttpGet("versions/{versionId:guid}")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> GetVersionDetail(Guid versionId)
    {
        var result = await Mediator.Send(new GetCourseVersionDetailQuery(versionId));
        return result is null ? NotFound($"Version {versionId} not found.") : Ok(result);
    }

    /// <summary>
    /// Manually takes a snapshot of the current course state.
    /// (Snapshots are also taken automatically before destructive updates.)
    /// </summary>
    [HttpPost("courses/{courseId:guid}/versions")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> CreateVersion(Guid courseId, [FromBody] CreateVersionRequest req)
    {
        var result = await Mediator.Send(new CreateCourseVersionCommand(
            courseId, CurrentUserId, req.ChangeNotes));
        return StatusCode(201, result);
    }

    /// <summary>
    /// Restores the course structure from a saved snapshot.
    /// The current state is snapshotted automatically before the rollback so it
    /// can itself be undone.
    /// </summary>
    [HttpPost("versions/{versionId:guid}/rollback")]
    [Authorize(Roles = "Admin")]  // Only admins can rollback — high-impact action
    public async Task<IActionResult> RollbackVersion(Guid versionId)
    {
        var result = await Mediator.Send(new RollbackCourseVersionCommand(versionId, CurrentUserId));
        return Ok(result);
    }

    // =========================================================================
    // SHARED RESOURCES
    // =========================================================================

    /// <summary>
    /// Returns the shared resource repository.
    /// Supports search by name/description/tags and filter by file type.
    /// </summary>
    [HttpGet("shared-resources")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> GetSharedResources(
        [FromQuery] string? search = null,
        [FromQuery] string? fileType = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var result = await Mediator.Send(new GetSharedResourcesQuery(search, fileType, page, pageSize));
        return Ok(result);
    }

    /// <summary>Registers a new shared resource (file must be pre-uploaded to storage).</summary>
    [HttpPost("shared-resources")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> CreateSharedResource([FromBody] CreateSharedResourceRequest req)
    {
        var result = await Mediator.Send(new CreateSharedResourceCommand(
            req.Name, req.Description, req.FileUrl,
            req.FileType, req.FileSizeBytes,
            req.MimeType, req.Tags,
            CurrentUserId
        ));
        return StatusCode(201, result);
    }

    /// <summary>Updates shared resource metadata (name, description, tags).</summary>
    [HttpPut("shared-resources/{resourceId:guid}")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> UpdateSharedResource(
        Guid resourceId, [FromBody] UpdateSharedResourceRequest req)
    {
        var result = await Mediator.Send(
            new UpdateSharedResourceCommand(resourceId, req.Name, req.Description, req.Tags));
        return Ok(result);
    }

    /// <summary>Soft-deletes a shared resource.</summary>
    [HttpDelete("shared-resources/{resourceId:guid}")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> DeleteSharedResource(Guid resourceId)
    {
        await Mediator.Send(new DeleteSharedResourceCommand(resourceId));
        return NoContent();
    }

    /// <summary>
    /// Attaches shared resources to a lesson (replaces existing links).
    /// Send an empty list to detach all resources from the lesson.
    /// </summary>
    [HttpPut("lessons/{lessonId:guid}/shared-resources")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> LinkSharedResources(
        Guid lessonId, [FromBody] LinkSharedResourcesRequest req)
    {
        await Mediator.Send(new LinkSharedResourcesToLessonCommand(lessonId, req.SharedResourceIds));
        return NoContent();
    }
}
