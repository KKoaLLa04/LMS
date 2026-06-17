using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using LMS.Application.DTOs;
using LMS.Application.Features.Courses.Queries;
using LMS.Application.Common.Interfaces;

namespace LMS.Application.Features.Courses.Handlers;

public class GetCourseBySlugHandler : IRequestHandler<GetCourseBySlugQuery, CourseDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetCourseBySlugHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<CourseDto?> Handle(GetCourseBySlugQuery request, CancellationToken ct)
    {
        var course = await _context.Courses.FirstOrDefaultAsync(c => c.Slug == request.Slug, ct);
        if (course is null) return null;
        return _mapper.Map<CourseDto>(course);
    }
}

public class GetCourseCurriculumHandler : IRequestHandler<GetCourseCurriculumQuery, object?>
{
    private readonly IApplicationDbContext _context;

    public GetCourseCurriculumHandler(IApplicationDbContext context) => _context = context;

    public async Task<object?> Handle(GetCourseCurriculumQuery request, CancellationToken ct)
    {
        var course = await _context.Courses
            .Where(c => c.Slug == request.Slug)
            .Select(c => new
            {
                c.Id,
                c.Title,
                Sections = c.Sections.OrderBy(s => s.OrderIndex).Select(s => new
                {
                    s.Id,
                    s.Title,
                    Lessons = s.Lessons.OrderBy(l => l.OrderIndex).Select(l => new
                    {
                        l.Id,
                        l.Title,
                        l.IsFree,
                        l.DurationSeconds,
                        l.VideoUrl
                    })
                })
            }).FirstOrDefaultAsync(ct);

        return course;
    }
}
