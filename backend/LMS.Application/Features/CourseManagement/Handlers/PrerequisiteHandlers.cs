using MediatR;
using Microsoft.EntityFrameworkCore;
using LMS.Application.Common.Interfaces;
using LMS.Application.DTOs.CourseManagement;
using LMS.Application.Features.CourseManagement.Commands;
using LMS.Application.Features.CourseManagement.Queries;
using LMS.Domain.Entities;

namespace LMS.Application.Features.CourseManagement.Handlers;

// ─────────────────────────────────────────────────────────────────────────────
// SET prerequisites  (replace-all strategy)
// ─────────────────────────────────────────────────────────────────────────────
/// <summary>
/// Replaces all prerequisite rows for a lesson with the supplied set.
/// Uses a soft-delete + re-insert strategy so audit history is preserved:
///   1. Soft-delete all existing prerequisites for the lesson.
///   2. For any prerequisite in the new set that already exists (even deleted),
///      restore it (IsDeleted = false).
///   3. Insert truly new ones.
/// Circular dependency check: if A requires B and B requires A we reject the
/// request to prevent infinite loops in the unlock-check algorithm.
/// </summary>
public class SetLessonPrerequisitesHandler : IRequestHandler<SetLessonPrerequisitesCommand, bool>
{
    private readonly IApplicationDbContext _db;
    public SetLessonPrerequisitesHandler(IApplicationDbContext db) => _db = db;

    public async Task<bool> Handle(SetLessonPrerequisitesCommand req, CancellationToken ct)
    {
        if (req.PrerequisiteLessonIds.Contains(req.LessonId))
            throw new InvalidOperationException("A lesson cannot be its own prerequisite.");

        await DetectCircularDependency(req.LessonId, req.PrerequisiteLessonIds, ct);

        // Load ALL (including soft-deleted) existing prerequisites for this lesson
        var existing = await _db.LessonPrerequisites
            .IgnoreQueryFilters()
            .Where(p => p.LessonId == req.LessonId)
            .ToListAsync(ct);

        // Soft-delete everything first
        foreach (var p in existing)
            p.IsDeleted = true;

        foreach (var prereqId in req.PrerequisiteLessonIds)
        {
            var match = existing.FirstOrDefault(p => p.PrerequisiteLessonId == prereqId);
            if (match is not null)
            {
                match.IsDeleted = false; // restore
            }
            else
            {
                _db.LessonPrerequisites.Add(new LessonPrerequisite
                {
                    LessonId = req.LessonId,
                    PrerequisiteLessonId = prereqId
                });
            }
        }

        await _db.SaveChangesAsync(ct);
        return true;
    }

    /// <summary>
    /// BFS-based circular dependency check.
    /// Ensures none of the proposed prerequisites (or their transitive dependencies)
    /// already depend on <paramref name="lessonId"/>.
    /// </summary>
    private async Task DetectCircularDependency(
        Guid lessonId,
        IReadOnlyList<Guid> proposedPrerequisites,
        CancellationToken ct)
    {
        // All existing prerequisites in the DB (for the entire course scope)
        var allPrereqs = await _db.LessonPrerequisites
            .AsNoTracking()
            .Where(p => !p.IsDeleted)
            .Select(p => new { p.LessonId, p.PrerequisiteLessonId })
            .ToListAsync(ct);

        // Build adjacency: lesson → what it requires
        var graph = allPrereqs
            .GroupBy(p => p.LessonId)
            .ToDictionary(g => g.Key, g => g.Select(p => p.PrerequisiteLessonId).ToHashSet());

        // Add proposed edges temporarily
        if (!graph.ContainsKey(lessonId))
            graph[lessonId] = [];

        foreach (var prereqId in proposedPrerequisites)
            graph[lessonId].Add(prereqId);

        // BFS from lessonId — if we reach lessonId again, it's a cycle
        var visited = new HashSet<Guid>();
        var queue = new Queue<Guid>(proposedPrerequisites);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            if (current == lessonId)
                throw new InvalidOperationException(
                    "Circular prerequisite dependency detected. The proposed chain would create an infinite loop.");

            if (visited.Add(current) && graph.TryGetValue(current, out var deps))
            {
                foreach (var dep in deps)
                    queue.Enqueue(dep);
            }
        }
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// CHECK lesson unlocked  (per-user)
// ─────────────────────────────────────────────────────────────────────────────
/// <summary>
/// Determines whether a lesson is accessible to a user by verifying that ALL
/// prerequisite lessons have been marked as completed in lesson_progresses.
/// </summary>
public class CheckLessonUnlockedHandler : IRequestHandler<CheckLessonUnlockedQuery, LessonUnlockedDto>
{
    private readonly IApplicationDbContext _db;
    public CheckLessonUnlockedHandler(IApplicationDbContext db) => _db = db;

    public async Task<LessonUnlockedDto> Handle(CheckLessonUnlockedQuery req, CancellationToken ct)
    {
        // Load all prerequisites for this lesson
        var prerequisites = await _db.LessonPrerequisites
            .AsNoTracking()
            .Where(p => p.LessonId == req.LessonId && !p.IsDeleted)
            .Include(p => p.PrerequisiteLesson)
            .ToListAsync(ct);

        if (!prerequisites.Any())
            return new LessonUnlockedDto(req.LessonId, true, []);

        // Load user's completed lessons (across all enrollments for this user)
        var completedIds = await _db.LessonProgresses
            .AsNoTracking()
            .Where(lp => lp.Enrollment.UserId == req.UserId
                      && lp.IsCompleted
                      && !lp.IsDeleted)
            .Select(lp => lp.LessonId)
            .ToHashSetAsync(ct);

        var unmet = prerequisites
            .Where(p => !completedIds.Contains(p.PrerequisiteLessonId))
            .Select(p => new UnmetPrerequisiteDto(
                p.PrerequisiteLessonId,
                p.PrerequisiteLesson?.Title ?? string.Empty
            ))
            .ToList();

        return new LessonUnlockedDto(req.LessonId, unmet.Count == 0, unmet);
    }
}
