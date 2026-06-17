using MediatR;
using LMS.Application.DTOs;

namespace LMS.Application.Features.Courses.Queries;

public record GetCourseByIdQuery(Guid Id) : IRequest<CourseDto?>;
public record GetAllCoursesQuery(int Page = 1, int PageSize = 20) : IRequest<IEnumerable<CourseDto>>;
