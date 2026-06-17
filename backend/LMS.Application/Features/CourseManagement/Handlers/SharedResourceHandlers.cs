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
// GET shared resources  (with search + type filter)
// ─────────────────────────────────────────────────────────────────────────────
public class GetSharedResourcesHandler : IRequestHandler<GetSharedResourcesQuery, IReadOnlyList<SharedResourceDto>>
{
    private readonly IApplicationDbContext _db;
    public GetSharedResourcesHandler(IApplicationDbContext db) => _db = db;

    public async Task<IReadOnlyList<SharedResourceDto>> Handle(GetSharedResourcesQuery req, CancellationToken ct)
    {
        var query = _db.SharedResources
            .AsNoTracking()
            .Include(sr => sr.UploadedBy)
            .Where(sr => !sr.IsDeleted);

        if (!string.IsNullOrWhiteSpace(req.SearchTerm))
        {
            var term = req.SearchTerm.ToLower();
            query = query.Where(sr =>
                sr.Name.ToLower().Contains(term) ||
                sr.Description.ToLower().Contains(term) ||
                sr.Tags.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(req.FileType) &&
            Enum.TryParse<ResourceType>(req.FileType, true, out var parsedType))
        {
            query = query.Where(sr => sr.FileType == parsedType);
        }

        return await query
            .OrderByDescending(sr => sr.CreatedAt)
            .Skip((req.Page - 1) * req.PageSize)
            .Take(req.PageSize)
            .Select(sr => new SharedResourceDto(
                sr.Id, sr.Name, sr.Description,
                sr.FileUrl, sr.FileType,
                sr.FileSizeBytes, sr.MimeType,
                sr.Tags, sr.UploadedBy.FullName,
                sr.CreatedAt
            ))
            .ToListAsync(ct);
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// CREATE shared resource
// ─────────────────────────────────────────────────────────────────────────────
public class CreateSharedResourceHandler : IRequestHandler<CreateSharedResourceCommand, SharedResourceDto>
{
    private readonly IApplicationDbContext _db;
    public CreateSharedResourceHandler(IApplicationDbContext db) => _db = db;

    public async Task<SharedResourceDto> Handle(CreateSharedResourceCommand req, CancellationToken ct)
    {
        var resource = new SharedResource
        {
            Name = req.Name,
            Description = req.Description,
            FileUrl = req.FileUrl,
            FileType = req.FileType,
            FileSizeBytes = req.FileSizeBytes,
            MimeType = req.MimeType,
            Tags = req.Tags,
            UploadedById = req.UploadedById
        };

        _db.SharedResources.Add(resource);
        await _db.SaveChangesAsync(ct);

        var uploader = await _db.Users.FindAsync([req.UploadedById], ct);
        return new SharedResourceDto(
            resource.Id, resource.Name, resource.Description,
            resource.FileUrl, resource.FileType,
            resource.FileSizeBytes, resource.MimeType,
            resource.Tags, uploader?.FullName ?? string.Empty,
            resource.CreatedAt
        );
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// UPDATE shared resource  (metadata only — URL and file are immutable)
// ─────────────────────────────────────────────────────────────────────────────
public class UpdateSharedResourceHandler : IRequestHandler<UpdateSharedResourceCommand, SharedResourceDto>
{
    private readonly IApplicationDbContext _db;
    public UpdateSharedResourceHandler(IApplicationDbContext db) => _db = db;

    public async Task<SharedResourceDto> Handle(UpdateSharedResourceCommand req, CancellationToken ct)
    {
        var resource = await _db.SharedResources
            .Include(sr => sr.UploadedBy)
            .FirstOrDefaultAsync(sr => sr.Id == req.ResourceId && !sr.IsDeleted, ct)
            ?? throw new KeyNotFoundException($"SharedResource {req.ResourceId} not found.");

        resource.Name = req.Name;
        resource.Description = req.Description;
        resource.Tags = req.Tags;

        await _db.SaveChangesAsync(ct);

        return new SharedResourceDto(
            resource.Id, resource.Name, resource.Description,
            resource.FileUrl, resource.FileType,
            resource.FileSizeBytes, resource.MimeType,
            resource.Tags, resource.UploadedBy.FullName,
            resource.CreatedAt
        );
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// DELETE shared resource (soft)
// ─────────────────────────────────────────────────────────────────────────────
public class DeleteSharedResourceHandler : IRequestHandler<DeleteSharedResourceCommand, bool>
{
    private readonly IApplicationDbContext _db;
    public DeleteSharedResourceHandler(IApplicationDbContext db) => _db = db;

    public async Task<bool> Handle(DeleteSharedResourceCommand req, CancellationToken ct)
    {
        var resource = await _db.SharedResources.FindAsync([req.ResourceId], ct)
            ?? throw new KeyNotFoundException($"SharedResource {req.ResourceId} not found.");

        resource.IsDeleted = true;
        await _db.SaveChangesAsync(ct);
        return true;
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// LINK shared resources to a lesson  (replace-all)
// ─────────────────────────────────────────────────────────────────────────────
public class LinkSharedResourcesToLessonHandler : IRequestHandler<LinkSharedResourcesToLessonCommand, bool>
{
    private readonly IApplicationDbContext _db;
    public LinkSharedResourcesToLessonHandler(IApplicationDbContext db) => _db = db;

    public async Task<bool> Handle(LinkSharedResourcesToLessonCommand req, CancellationToken ct)
    {
        // Validate lesson exists
        var lessonExists = await _db.Lessons.AnyAsync(l => l.Id == req.LessonId && !l.IsDeleted, ct);
        if (!lessonExists)
            throw new KeyNotFoundException($"Lesson {req.LessonId} not found.");

        // Soft-delete all existing links
        var existing = await _db.LessonSharedResources
            .IgnoreQueryFilters()
            .Where(lsr => lsr.LessonId == req.LessonId)
            .ToListAsync(ct);

        foreach (var link in existing)
            link.IsDeleted = true;

        // Restore or insert
        foreach (var resourceId in req.SharedResourceIds)
        {
            var match = existing.FirstOrDefault(lsr => lsr.SharedResourceId == resourceId);
            if (match is not null)
                match.IsDeleted = false;
            else
                _db.LessonSharedResources.Add(new LessonSharedResource
                {
                    LessonId = req.LessonId,
                    SharedResourceId = resourceId
                });
        }

        await _db.SaveChangesAsync(ct);
        return true;
    }
}
