using MediatR;
using LMS.Application.DTOs;

namespace LMS.Application.Features.Courses.Commands;

public record CreateCourseCommand(string Title, string Description, decimal Price, Guid InstructorId) : IRequest<CourseDto>;
public record UpdateCourseCommand(Guid Id, string Title, string Description, decimal Price) : IRequest<CourseDto>;
public record PublishCourseCommand(Guid Id) : IRequest<bool>;
public record DeleteCourseCommand(Guid Id) : IRequest<bool>;
