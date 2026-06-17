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
// GET course structure
// ─────────────────────────────────────────────────────────────────────────────
public class GetCourseStructureHandler : IRequestHandler<GetCourseStructureQuery, CourseStructureDto?>
{
    private readonly IApplicationDbContext _db;
    public GetCourseStructureHandler(IApplicationDbContext db) => _db = db;

    public async Task<CourseStructureDto?> Handle(GetCourseStructureQuery req, CancellationToken ct)
    {
        var course = await _db.Courses
            .AsNoTracking()
            .Include(c => c.Sections.Where(s => !s.IsDeleted).OrderBy(s => s.OrderIndex))
                .ThenInclude(s => s.Lessons.Where(l => !l.IsDeleted).OrderBy(l => l.OrderIndex))
                    .ThenInclude(l => l.Prerequisites.Where(p => !p.IsDeleted))
                        .ThenInclude(p => p.PrerequisiteLesson)
            .Include(c => c.Sections)
                .ThenInclude(s => s.Lessons)
                    .ThenInclude(l => l.SharedResources.Where(sr => !sr.IsDeleted))
                        .ThenInclude(sr => sr.SharedResource)
            .FirstOrDefaultAsync(c => c.Id == req.CourseId && !c.IsDeleted, ct);

        if (course is null) return null;

        // Pre-fetch completed lesson IDs for the requesting user so we can
        // compute IsLocked without hitting the DB per lesson.
        HashSet<Guid> completedLessonIds = [];
        if (req.UserId.HasValue)
        {
            completedLessonIds = await _db.LessonProgresses
                .AsNoTracking()
                .Where(lp => lp.Enrollment.UserId == req.UserId && lp.IsCompleted && !lp.IsDeleted)
                .Select(lp => lp.LessonId)
                .ToHashSetAsync(ct);
        }

        var sections = course.Sections.Select(s => new SectionStructureDto(
            s.Id,
            s.Title,
            s.OrderIndex,
            s.Lessons.Count,
            s.Lessons.Select(l => MapLesson(l, completedLessonIds)).ToList()
        )).ToList();

        return new CourseStructureDto(
            course.Id, course.Title, course.Description,
            course.ThumbnailUrl, course.Price,
            course.Status, course.Level,
            sections.Count,
            sections.Sum(s => s.LessonCount),
            sections
        );
    }

    private static LessonStructureDto MapLesson(Lesson l, HashSet<Guid> completed)
    {
        var prereqs = l.Prerequisites.Select(p => new PrerequisiteDto(
            p.Id,
            p.PrerequisiteLessonId,
            p.PrerequisiteLesson?.Title ?? string.Empty,
            completed.Contains(p.PrerequisiteLessonId)
        )).ToList();

        bool isLocked = prereqs.Any(p => !p.IsCompleted);

        var resources = l.SharedResources.Select(sr => new SharedResourceSummaryDto(
            sr.SharedResourceId,
            sr.SharedResource?.Name ?? string.Empty,
            sr.SharedResource?.FileType ?? ResourceType.Other,
            sr.SharedResource?.FileUrl ?? string.Empty
        )).ToList();

        return new LessonStructureDto(
            l.Id, l.Title, l.Description,
            l.Type, l.ContentType,
            string.IsNullOrEmpty(l.ContentUrl) ? l.VideoUrl : l.ContentUrl,
            l.ContentSizeBytes,
            l.DurationSeconds, l.OrderIndex, l.IsFree,
            isLocked, prereqs, resources
        );
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// CREATE section
// ─────────────────────────────────────────────────────────────────────────────
public class CreateSectionHandler : IRequestHandler<CreateSectionCommand, SectionStructureDto>
{
    private readonly IApplicationDbContext _db;
    public CreateSectionHandler(IApplicationDbContext db) => _db = db;

    public async Task<SectionStructureDto> Handle(CreateSectionCommand req, CancellationToken ct)
    {
        // Append at the end: max(orderIndex) + 1 within the course
        int nextOrder = await _db.Sections
            .Where(s => s.CourseId == req.CourseId && !s.IsDeleted)
            .Select(s => (int?)s.OrderIndex)
            .MaxAsync(ct) ?? -1;

        var section = new Section
        {
            CourseId = req.CourseId,
            Title = req.Title,
            OrderIndex = nextOrder + 1
        };

        _db.Sections.Add(section);
        await _db.SaveChangesAsync(ct);

        return new SectionStructureDto(section.Id, section.Title, section.OrderIndex, 0, []);
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// UPDATE section
// ─────────────────────────────────────────────────────────────────────────────
public class UpdateSectionHandler : IRequestHandler<UpdateSectionCommand, SectionStructureDto>
{
    private readonly IApplicationDbContext _db;
    public UpdateSectionHandler(IApplicationDbContext db) => _db = db;

    public async Task<SectionStructureDto> Handle(UpdateSectionCommand req, CancellationToken ct)
    {
        var section = await _db.Sections
            .Include(s => s.Lessons.Where(l => !l.IsDeleted))
            .FirstOrDefaultAsync(s => s.Id == req.SectionId && !s.IsDeleted, ct)
            ?? throw new KeyNotFoundException($"Section {req.SectionId} not found.");

        section.Title = req.Title;
        await _db.SaveChangesAsync(ct);
        return new SectionStructureDto(section.Id, section.Title, section.OrderIndex, section.Lessons.Count, []);
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// DELETE section (soft)
// ─────────────────────────────────────────────────────────────────────────────
public class DeleteSectionHandler : IRequestHandler<DeleteSectionCommand, bool>
{
    private readonly IApplicationDbContext _db;
    public DeleteSectionHandler(IApplicationDbContext db) => _db = db;

    public async Task<bool> Handle(DeleteSectionCommand req, CancellationToken ct)
    {
        var section = await _db.Sections.FindAsync([req.SectionId], ct)
            ?? throw new KeyNotFoundException($"Section {req.SectionId} not found.");

        section.IsDeleted = true;
        await _db.SaveChangesAsync(ct);
        return true;
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// CREATE lesson
// ─────────────────────────────────────────────────────────────────────────────
public class CreateLessonHandler : IRequestHandler<CreateLessonCommand, LessonStructureDto>
{
    private readonly IApplicationDbContext _db;
    public CreateLessonHandler(IApplicationDbContext db) => _db = db;

    public async Task<LessonStructureDto> Handle(CreateLessonCommand req, CancellationToken ct)
    {
        int nextOrder = await _db.Lessons
            .Where(l => l.SectionId == req.SectionId && !l.IsDeleted)
            .Select(l => (int?)l.OrderIndex)
            .MaxAsync(ct) ?? -1;

        var lesson = new Lesson
        {
            SectionId = req.SectionId,
            Title = req.Title,
            Description = req.Description,
            Type = req.Type,
            ContentType = req.ContentType,
            ContentUrl = req.ContentUrl,
            ContentSizeBytes = req.ContentSizeBytes,
            DurationSeconds = req.DurationSeconds,
            IsFree = req.IsFree,
            OrderIndex = nextOrder + 1
        };

        _db.Lessons.Add(lesson);
        await _db.SaveChangesAsync(ct);

        return new LessonStructureDto(
            lesson.Id, lesson.Title, lesson.Description,
            lesson.Type, lesson.ContentType, lesson.ContentUrl,
            lesson.ContentSizeBytes, lesson.DurationSeconds,
            lesson.OrderIndex, lesson.IsFree,
            false, [], []
        );
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// UPDATE lesson
// ─────────────────────────────────────────────────────────────────────────────
public class UpdateLessonHandler : IRequestHandler<UpdateLessonCommand, LessonStructureDto>
{
    private readonly IApplicationDbContext _db;
    public UpdateLessonHandler(IApplicationDbContext db) => _db = db;

    public async Task<LessonStructureDto> Handle(UpdateLessonCommand req, CancellationToken ct)
    {
        var lesson = await _db.Lessons.FindAsync([req.LessonId], ct)
            ?? throw new KeyNotFoundException($"Lesson {req.LessonId} not found.");

        lesson.Title = req.Title;
        lesson.Description = req.Description;
        lesson.Type = req.Type;
        lesson.ContentType = req.ContentType;
        lesson.ContentUrl = req.ContentUrl;
        lesson.ContentSizeBytes = req.ContentSizeBytes;
        lesson.DurationSeconds = req.DurationSeconds;
        lesson.IsFree = req.IsFree;

        await _db.SaveChangesAsync(ct);

        return new LessonStructureDto(
            lesson.Id, lesson.Title, lesson.Description,
            lesson.Type, lesson.ContentType, lesson.ContentUrl,
            lesson.ContentSizeBytes, lesson.DurationSeconds,
            lesson.OrderIndex, lesson.IsFree,
            false, [], []
        );
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// DELETE lesson (soft)
// ─────────────────────────────────────────────────────────────────────────────
public class DeleteLessonHandler : IRequestHandler<DeleteLessonCommand, bool>
{
    private readonly IApplicationDbContext _db;
    public DeleteLessonHandler(IApplicationDbContext db) => _db = db;

    public async Task<bool> Handle(DeleteLessonCommand req, CancellationToken ct)
    {
        var lesson = await _db.Lessons.FindAsync([req.LessonId], ct)
            ?? throw new KeyNotFoundException($"Lesson {req.LessonId} not found.");

        lesson.IsDeleted = true;
        await _db.SaveChangesAsync(ct);
        return true;
    }
}
