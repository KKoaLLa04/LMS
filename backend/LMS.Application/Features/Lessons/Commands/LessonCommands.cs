using MediatR;
using LMS.Application.DTOs;

namespace LMS.Application.Features.Lessons.Commands;

public record CreateLessonCommand(string Title, Guid SectionId, bool IsFree = false) : IRequest<LessonDto>;
public record UpdateLessonCommand(Guid Id, string Title, bool IsFree) : IRequest<LessonDto>;
public record InitiateVideoUploadCommand(Guid LessonId, string FileName, string ContentType) : IRequest<string>; // returns presigned URL
public record CompleteVideoUploadCommand(Guid LessonId, string ObjectName) : IRequest<bool>;
