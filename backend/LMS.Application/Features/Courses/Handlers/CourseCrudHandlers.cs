using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using LMS.Application.DTOs;
using LMS.Application.Features.Courses.Commands;
using LMS.Application.Features.Courses.Queries;
using LMS.Application.Common.Interfaces;
using LMS.Domain.Entities;

namespace LMS.Application.Features.Courses.Handlers;

public class GetAllCoursesHandler : IRequestHandler<GetAllCoursesQuery, IEnumerable<CourseDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetAllCoursesHandler(IApplicationDbContext context, IMapper mapper) { _context = context; _mapper = mapper; }

    public async Task<IEnumerable<CourseDto>> Handle(GetAllCoursesQuery request, CancellationToken ct)
    {
        return await _context.Courses
            .Where(c => !c.IsDeleted)
            .OrderByDescending(c => c.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(c => new CourseDto(c.Id, c.Title, c.Description, c.ThumbnailUrl, c.Price, c.IsPublished, c.InstructorId))
            .ToListAsync(ct);
    }
}

public class GetCourseByIdHandler : IRequestHandler<GetCourseByIdQuery, CourseDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetCourseByIdHandler(IApplicationDbContext context, IMapper mapper) { _context = context; _mapper = mapper; }

    public async Task<CourseDto?> Handle(GetCourseByIdQuery request, CancellationToken ct)
    {
        var c = await _context.Courses.FindAsync(new object[] { request.Id }, ct);
        if (c is null) return null;
        return _mapper.Map<CourseDto>(c);
    }
}

public class CreateCourseHandler : IRequestHandler<CreateCourseCommand, CourseDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public CreateCourseHandler(IApplicationDbContext context, IMapper mapper) { _context = context; _mapper = mapper; }

    public async Task<CourseDto> Handle(CreateCourseCommand request, CancellationToken ct)
    {
        var course = new Course { Title = request.Title, Description = request.Description, Price = request.Price, InstructorId = request.InstructorId };
        _context.Courses.Add(course);
        await _context.SaveChangesAsync(ct);
        return _mapper.Map<CourseDto>(course);
    }
}

public class UpdateCourseHandler : IRequestHandler<UpdateCourseCommand, CourseDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public UpdateCourseHandler(IApplicationDbContext context, IMapper mapper) { _context = context; _mapper = mapper; }

    public async Task<CourseDto> Handle(UpdateCourseCommand request, CancellationToken ct)
    {
        var course = await _context.Courses.FindAsync(new object[] { request.Id }, ct);
        if (course is null) throw new KeyNotFoundException("Course not found");
        course.Title = request.Title;
        course.Description = request.Description;
        course.Price = request.Price;
        await _context.SaveChangesAsync(ct);
        return _mapper.Map<CourseDto>(course);
    }
}

public class PublishCourseHandler : IRequestHandler<PublishCourseCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public PublishCourseHandler(IApplicationDbContext context) => _context = context;

    public async Task<bool> Handle(PublishCourseCommand request, CancellationToken ct)
    {
        var course = await _context.Courses.FindAsync(new object[] { request.Id }, ct);
        if (course is null) throw new KeyNotFoundException("Course not found");
        course.IsPublished = true;
        await _context.SaveChangesAsync(ct);
        return true;
    }
}

public class DeleteCourseHandler : IRequestHandler<DeleteCourseCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public DeleteCourseHandler(IApplicationDbContext context) => _context = context;

    public async Task<bool> Handle(DeleteCourseCommand request, CancellationToken ct)
    {
        var course = await _context.Courses.FindAsync(new object[] { request.Id }, ct);
        if (course is null) throw new KeyNotFoundException("Course not found");
        course.IsDeleted = true;
        await _context.SaveChangesAsync(ct);
        return true;
    }
}
