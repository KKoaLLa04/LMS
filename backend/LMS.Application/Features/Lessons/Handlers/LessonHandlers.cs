using AutoMapper;
using MediatR;
using LMS.Application.Common.Interfaces;
using LMS.Application.DTOs;
using LMS.Application.Features.Lessons.Commands;
using LMS.Domain.Entities;

namespace LMS.Application.Features.Lessons.Handlers;

public class CreateLessonHandler : IRequestHandler<CreateLessonCommand, LessonDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public CreateLessonHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<LessonDto> Handle(CreateLessonCommand request, CancellationToken ct)
    {
        var lesson = new Lesson
        {
            Title = request.Title,
            SectionId = request.SectionId,
            IsFree = request.IsFree
        };
        _context.Lessons.Add(lesson);
        await _context.SaveChangesAsync(ct);
        return _mapper.Map<LessonDto>(lesson);
    }
}

public class UpdateLessonHandler : IRequestHandler<UpdateLessonCommand, LessonDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public UpdateLessonHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<LessonDto> Handle(UpdateLessonCommand request, CancellationToken ct)
    {
        var lesson = await _context.Lessons.FindAsync(new object[] { request.Id }, ct);
        if (lesson is null) throw new KeyNotFoundException("Lesson not found");
        lesson.Title = request.Title;
        lesson.IsFree = request.IsFree;
        await _context.SaveChangesAsync(ct);
        return _mapper.Map<LessonDto>(lesson);
    }
}

public class InitiateVideoUploadHandler : IRequestHandler<InitiateVideoUploadCommand, string>
{
    private readonly IStorageService _storageService;

    public InitiateVideoUploadHandler(IStorageService storageService) => _storageService = storageService;

    public async Task<string> Handle(InitiateVideoUploadCommand request, CancellationToken ct)
    {
        var objectName = $"lessons/{request.LessonId}/{Guid.NewGuid()}_{request.FileName}";
        var url = await _storageService.GeneratePresignedPutUrlAsync(objectName, TimeSpan.FromMinutes(30), request.ContentType, ct);
        return url;
    }
}

public class CompleteVideoUploadHandler : IRequestHandler<CompleteVideoUploadCommand, bool>
{
    private readonly IVideoProcessingService _videoProcessingService;

    public CompleteVideoUploadHandler(IVideoProcessingService videoProcessingService) => _videoProcessingService = videoProcessingService;

    public async Task<bool> Handle(CompleteVideoUploadCommand request, CancellationToken ct)
    {
        await _videoProcessingService.EnqueueProcessingAsync(request.ObjectName, request.LessonId, ct);
        return true;
    }
}
