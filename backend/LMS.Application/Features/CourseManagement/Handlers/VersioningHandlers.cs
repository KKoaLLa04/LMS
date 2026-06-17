using System.Text.Json;
using MediatR;
using Microsoft.EntityFrameworkCore;
using LMS.Application.Common.Interfaces;
using LMS.Application.DTOs.CourseManagement;
using LMS.Application.Features.CourseManagement.Commands;
using LMS.Application.Features.CourseManagement.Queries;
using LMS.Domain.Entities;
using LMS.Domain.Enums;

namespace LMS.Application.Features.CourseManagement.Handlers;

// ─────────────────────────────────────────────────────────────────────────────
// GET all versions for a course
// ─────────────────────────────────────────────────────────────────────────────
public class GetCourseVersionsHandler : IRequestHandler<GetCourseVersionsQuery, IReadOnlyList<CourseVersionDto>>
{
    private readonly IApplicationDbContext _db;
    public GetCourseVersionsHandler(IApplicationDbContext db) => _db = db;

    public async Task<IReadOnlyList<CourseVersionDto>> Handle(GetCourseVersionsQuery req, CancellationToken ct)
    {
        return await _db.CourseVersions
            .AsNoTracking()
            .Where(cv => cv.CourseId == req.CourseId && !cv.IsDeleted)
            .Include(cv => cv.CreatedBy)
            .OrderByDescending(cv => cv.VersionNumber)
            .Select(cv => new CourseVersionDto(
                cv.Id, cv.CourseId, cv.VersionNumber,
                cv.ChangeNotes,
                cv.CreatedBy.FullName,
                cv.CreatedAt
            ))
            .ToListAsync(ct);
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// GET single version detail  (with deserialized snapshot)
// ─────────────────────────────────────────────────────────────────────────────
public class GetCourseVersionDetailHandler : IRequestHandler<GetCourseVersionDetailQuery, CourseVersionDetailDto?>
{
    private readonly IApplicationDbContext _db;
    public GetCourseVersionDetailHandler(IApplicationDbContext db) => _db = db;

    public async Task<CourseVersionDetailDto?> Handle(GetCourseVersionDetailQuery req, CancellationToken ct)
    {
        var cv = await _db.CourseVersions
            .AsNoTracking()
            .Include(v => v.CreatedBy)
            .FirstOrDefaultAsync(v => v.Id == req.CourseVersionId && !v.IsDeleted, ct);

        if (cv is null) return null;

        var snapshot = JsonSerializer.Deserialize<CourseStructureDto>(cv.Snapshot)
            ?? throw new InvalidOperationException($"Snapshot for version {cv.Id} is corrupt.");

        return new CourseVersionDetailDto(
            cv.Id, cv.CourseId, cv.VersionNumber,
            cv.ChangeNotes, cv.CreatedBy.FullName,
            cv.CreatedAt, snapshot
        );
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// CREATE version  (snapshot current state)
// ─────────────────────────────────────────────────────────────────────────────
/// <summary>
/// Serializes the full course tree to JSON and stores it as an immutable snapshot.
/// VersionNumber is MAX(existing) + 1, which is safe because the operation
/// runs inside a single SaveChanges call (EF Core concurrency token on RowVersion
/// or optimistic concurrency should be added for high-throughput systems).
/// </summary>
public class CreateCourseVersionHandler : IRequestHandler<CreateCourseVersionCommand, CourseVersionDto>
{
    private readonly IApplicationDbContext _db;
    private readonly IMediator _mediator;

    public CreateCourseVersionHandler(IApplicationDbContext db, IMediator mediator)
    {
        _db = db;
        _mediator = mediator;
    }

    public async Task<CourseVersionDto> Handle(CreateCourseVersionCommand req, CancellationToken ct)
    {
        // Re-use the structure query to get the full tree (no userId → no lock computation)
        var structure = await _mediator.Send(new GetCourseStructureQuery(req.CourseId), ct)
            ?? throw new KeyNotFoundException($"Course {req.CourseId} not found.");

        int nextVersion = await _db.CourseVersions
            .Where(cv => cv.CourseId == req.CourseId && !cv.IsDeleted)
            .Select(cv => (int?)cv.VersionNumber)
            .MaxAsync(ct) ?? 0;
        nextVersion++;

        var snapshot = JsonSerializer.Serialize(structure);

        var version = new CourseVersion
        {
            CourseId = req.CourseId,
            VersionNumber = nextVersion,
            Snapshot = snapshot,
            ChangeNotes = req.ChangeNotes,
            CreatedById = req.CreatedById
        };

        _db.CourseVersions.Add(version);
        await _db.SaveChangesAsync(ct);

        var creator = await _db.Users.FindAsync([req.CreatedById], ct);
        return new CourseVersionDto(
            version.Id, version.CourseId, version.VersionNumber,
            version.ChangeNotes, creator?.FullName ?? string.Empty,
            version.CreatedAt
        );
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// ROLLBACK to a saved version
// ─────────────────────────────────────────────────────────────────────────────
/// <summary>
/// Restores a course from a JSON snapshot. Strategy:
///   1. Snapshot the CURRENT state first (so the rollback itself is reversible).
///   2. Deserialize the target snapshot.
///   3. Soft-delete all current sections/lessons.
///   4. Insert the snapshot's sections and lessons with new Guid IDs.
///   5. Prerequisite and resource links are NOT restored in this implementation
///      (they reference lesson IDs that no longer exist). A follow-up ticket
///      should track snapshot-complete restores with ID remapping.
/// </summary>
public class RollbackCourseVersionHandler : IRequestHandler<RollbackCourseVersionCommand, CourseVersionDto>
{
    private readonly IApplicationDbContext _db;
    private readonly IMediator _mediator;

    public RollbackCourseVersionHandler(IApplicationDbContext db, IMediator mediator)
    {
        _db = db;
        _mediator = mediator;
    }

    public async Task<CourseVersionDto> Handle(RollbackCourseVersionCommand req, CancellationToken ct)
    {
        var target = await _db.CourseVersions
            .FirstOrDefaultAsync(cv => cv.Id == req.CourseVersionId && !cv.IsDeleted, ct)
            ?? throw new KeyNotFoundException($"CourseVersion {req.CourseVersionId} not found.");

        var targetSnapshot = JsonSerializer.Deserialize<CourseStructureDto>(target.Snapshot)
            ?? throw new InvalidOperationException("Target snapshot is corrupt.");

        // 1. Snapshot the current state before overwriting
        await _mediator.Send(new CreateCourseVersionCommand(
            target.CourseId,
            req.ExecutedById,
            $"Auto-snapshot before rollback to version {target.VersionNumber}"
        ), ct);

        // 2. Soft-delete current sections (cascade soft-delete handled via EF Cascade in DB)
        var currentSections = await _db.Sections
            .Where(s => s.CourseId == target.CourseId && !s.IsDeleted)
            .ToListAsync(ct);
        foreach (var s in currentSections)
            s.IsDeleted = true;
        await _db.SaveChangesAsync(ct);

        // 3. Restore sections and lessons from the snapshot
        foreach (var snapSection in targetSnapshot.Sections)
        {
            var newSection = new Section
            {
                CourseId = target.CourseId,
                Title = snapSection.Title,
                OrderIndex = snapSection.OrderIndex
            };
            _db.Sections.Add(newSection);
            await _db.SaveChangesAsync(ct); // flush to get the new section Id

            foreach (var snapLesson in snapSection.Lessons)
            {
                var newLesson = new Lesson
                {
                    SectionId = newSection.Id,
                    Title = snapLesson.Title,
                    Description = snapLesson.Description,
                    Type = snapLesson.Type,
                    ContentType = snapLesson.ContentType,
                    ContentUrl = snapLesson.ContentUrl,
                    ContentSizeBytes = snapLesson.ContentSizeBytes,
                    DurationSeconds = snapLesson.DurationSeconds,
                    OrderIndex = snapLesson.OrderIndex,
                    IsFree = snapLesson.IsFree
                };
                _db.Lessons.Add(newLesson);
            }
            await _db.SaveChangesAsync(ct);
        }

        // 4. Return the latest version (the auto-snapshot we just created)
        var latestVersion = await _db.CourseVersions
            .Include(cv => cv.CreatedBy)
            .Where(cv => cv.CourseId == target.CourseId && !cv.IsDeleted)
            .OrderByDescending(cv => cv.VersionNumber)
            .FirstAsync(ct);

        return new CourseVersionDto(
            latestVersion.Id, latestVersion.CourseId, latestVersion.VersionNumber,
            latestVersion.ChangeNotes, latestVersion.CreatedBy.FullName,
            latestVersion.CreatedAt
        );
    }
}
