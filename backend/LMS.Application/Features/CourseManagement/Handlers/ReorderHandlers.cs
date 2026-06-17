using MediatR;
using Microsoft.EntityFrameworkCore;
using LMS.Application.Common.Interfaces;
using LMS.Application.Features.CourseManagement.Commands;

namespace LMS.Application.Features.CourseManagement.Handlers;

// ─────────────────────────────────────────────────────────────────────────────
// REORDER sections
// ─────────────────────────────────────────────────────────────────────────────
/// <summary>
/// Algorithm: the client sends the final ordered list of section IDs.
/// We assign OrderIndex = position in that list (0-based).
///
/// The composite unique index (course_id, order_index) prevents conflicts.
/// To avoid transient constraint violations we:
///   1. Temporarily assign all to a high negative sentinel
///   2. Assign the final values
/// This avoids any overlap window during the update.
/// </summary>
public class ReorderSectionsHandler : IRequestHandler<ReorderSectionsCommand, bool>
{
    private readonly IApplicationDbContext _db;
    public ReorderSectionsHandler(IApplicationDbContext db) => _db = db;

    public async Task<bool> Handle(ReorderSectionsCommand req, CancellationToken ct)
    {
        var sections = await _db.Sections
            .Where(s => s.CourseId == req.CourseId && !s.IsDeleted)
            .ToListAsync(ct);

        if (sections.Count != req.OrderedSectionIds.Count)
            throw new InvalidOperationException(
                "OrderedSectionIds must contain exactly all non-deleted section IDs for the course.");

        // Validate all supplied IDs actually belong to this course
        var courseIds = sections.Select(s => s.Id).ToHashSet();
        if (req.OrderedSectionIds.Any(id => !courseIds.Contains(id)))
            throw new InvalidOperationException("One or more section IDs do not belong to this course.");

        // Step 1 — move all to sentinel values to avoid unique-index collisions
        int sentinel = -(sections.Count + 100);
        foreach (var s in sections)
        {
            s.OrderIndex = sentinel--;
        }
        await _db.SaveChangesAsync(ct);

        // Step 2 — assign final order
        var lookup = sections.ToDictionary(s => s.Id);
        for (int i = 0; i < req.OrderedSectionIds.Count; i++)
        {
            lookup[req.OrderedSectionIds[i]].OrderIndex = i;
        }
        await _db.SaveChangesAsync(ct);
        return true;
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// REORDER lessons within a section
// ─────────────────────────────────────────────────────────────────────────────
/// <summary>
/// Identical sentinel strategy as ReorderSections, applied to lessons.
/// </summary>
public class ReorderLessonsHandler : IRequestHandler<ReorderLessonsCommand, bool>
{
    private readonly IApplicationDbContext _db;
    public ReorderLessonsHandler(IApplicationDbContext db) => _db = db;

    public async Task<bool> Handle(ReorderLessonsCommand req, CancellationToken ct)
    {
        var lessons = await _db.Lessons
            .Where(l => l.SectionId == req.SectionId && !l.IsDeleted)
            .ToListAsync(ct);

        if (lessons.Count != req.OrderedLessonIds.Count)
            throw new InvalidOperationException(
                "OrderedLessonIds must contain exactly all non-deleted lesson IDs for the section.");

        var sectionIds = lessons.Select(l => l.Id).ToHashSet();
        if (req.OrderedLessonIds.Any(id => !sectionIds.Contains(id)))
            throw new InvalidOperationException("One or more lesson IDs do not belong to this section.");

        // Step 1 — sentinel pass
        int sentinel = -(lessons.Count + 100);
        foreach (var l in lessons)
        {
            l.OrderIndex = sentinel--;
        }
        await _db.SaveChangesAsync(ct);

        // Step 2 — final order
        var lookup = lessons.ToDictionary(l => l.Id);
        for (int i = 0; i < req.OrderedLessonIds.Count; i++)
        {
            lookup[req.OrderedLessonIds[i]].OrderIndex = i;
        }
        await _db.SaveChangesAsync(ct);
        return true;
    }
}
