using MediatR;
using LMS.Application.DTOs;

namespace LMS.Application.Features.Courses.Queries;

public record GetCourseBySlugQuery(string Slug) : IRequest<CourseDto?>;
public record GetCourseCurriculumQuery(string Slug) : IRequest<object?>; // return full curriculum (sections + lessons)
