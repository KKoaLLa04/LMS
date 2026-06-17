using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LMS.Application.DTOs;
using LMS.Application.Features.Organizations;

namespace LMS.API.Controllers;

[Authorize]
public class ClassroomsController : BaseApiController
{
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] Guid? departmentId, [FromQuery] string? search,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20,
        CancellationToken ct = default) =>
        Ok(await Mediator.Send(new GetClassroomsQuery(departmentId, search, page, pageSize), ct));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct) =>
        Ok(await Mediator.Send(new GetClassroomByIdQuery(id), ct));

    [Authorize(Roles = "Admin,Manager,Instructor")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateClassroomRequest request, CancellationToken ct) =>
        Ok(await Mediator.Send(new CreateClassroomCommand(request.DepartmentId, request.Name, request.Description, request.Code), ct));

    [Authorize(Roles = "Admin,Manager,Instructor")]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateClassroomRequest request, CancellationToken ct) =>
        Ok(await Mediator.Send(new UpdateClassroomCommand(id, request.Name, request.Description, request.Code, request.IsActive), ct));

    [Authorize(Roles = "Admin,Manager")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct) =>
        Ok(await Mediator.Send(new DeleteClassroomCommand(id), ct));

    // Members
    [HttpGet("{id:guid}/members")]
    public async Task<IActionResult> GetMembers(Guid id, CancellationToken ct) =>
        Ok(await Mediator.Send(new GetClassMembersQuery(id), ct));

    [Authorize(Roles = "Admin,Manager,Instructor")]
    [HttpPost("{id:guid}/members")]
    public async Task<IActionResult> AddMember(Guid id, [FromBody] AddClassMemberRequest request, CancellationToken ct) =>
        Ok(await Mediator.Send(new AddClassMemberCommand(id, request.UserId, request.Role), ct));

    [Authorize(Roles = "Admin,Manager,Instructor")]
    [HttpDelete("{id:guid}/members/{userId:guid}")]
    public async Task<IActionResult> RemoveMember(Guid id, Guid userId, CancellationToken ct) =>
        Ok(await Mediator.Send(new RemoveClassMemberCommand(id, userId), ct));
}
