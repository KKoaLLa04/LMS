using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LMS.Application.Features.Lessons.Commands;

namespace LMS.API.Controllers;

[Authorize]
public class LessonsController : BaseApiController
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateLessonCommand cmd, CancellationToken ct = default) =>
        Ok(await Mediator.Send(cmd, ct));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateLessonCommand cmd, CancellationToken ct = default) =>
        Ok(await Mediator.Send(cmd with { Id = id }, ct));

    [HttpPost("{id:guid}/video")]
    public async Task<IActionResult> InitiateVideoUpload(Guid id, [FromBody] InitiateVideoUploadRequest req, CancellationToken ct = default)
    {
        var url = await Mediator.Send(new InitiateVideoUploadCommand(id, req.FileName, req.ContentType), ct);
        return Ok(new { UploadUrl = url });
    }

    [HttpPost("{id:guid}/video/complete")]
    public async Task<IActionResult> CompleteVideoUpload(Guid id, [FromBody] CompleteVideoUploadRequest req, CancellationToken ct = default)
    {
        await Mediator.Send(new CompleteVideoUploadCommand(id, req.ObjectName), ct);
        return Ok();
    }

    public record InitiateVideoUploadRequest(string FileName, string ContentType);
    public record CompleteVideoUploadRequest(string ObjectName);
}
