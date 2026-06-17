using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LMS.Application.Features.Courses.Commands;
using LMS.Application.Features.Courses.Queries;

namespace LMS.API.Controllers;

[Authorize]
public class CoursesController : BaseApiController
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default) =>
        Ok(await Mediator.Send(new GetAllCoursesQuery(page, pageSize), ct));

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct) =>
        Ok(await Mediator.Send(new GetCourseByIdQuery(id), ct));

    [HttpGet("slug/{slug}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetBySlug(string slug, CancellationToken ct) =>
        Ok(await Mediator.Send(new GetCourseBySlugQuery(slug), ct));

    [HttpGet("slug/{slug}/curriculum")]
    public async Task<IActionResult> GetCurriculum(string slug, CancellationToken ct) =>
        Ok(await Mediator.Send(new GetCourseCurriculumQuery(slug), ct));

    [HttpPost]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> Create([FromBody] CreateCourseCommand command, CancellationToken ct) =>
        Ok(await Mediator.Send(command, ct));

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCourseCommand command, CancellationToken ct) =>
        Ok(await Mediator.Send(command with { Id = id }, ct));

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct) =>
        Ok(await Mediator.Send(new DeleteCourseCommand(id), ct));

    [HttpPost("{id:guid}/publish")]
    [Authorize(Roles = "Instructor")]
    public async Task<IActionResult> Publish(Guid id, CancellationToken ct) =>
        Ok(await Mediator.Send(new PublishCourseCommand(id), ct));
}
