using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LMS.Application.Features.Users;

namespace LMS.API.Controllers;

[Authorize]
public class UsersController : BaseApiController
{
    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? search, [FromQuery] string? role,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20,
        CancellationToken ct = default) =>
        Ok(await Mediator.Send(new GetAllUsersQuery(search, role, page, pageSize), ct));

    [Authorize(Roles = "Admin")]
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct) =>
        Ok(await Mediator.Send(new GetUserByIdQuery(id), ct));

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:guid}/role")]
    public async Task<IActionResult> UpdateRole(Guid id, [FromBody] UpdateUserRoleCommand command, CancellationToken ct) =>
        Ok(await Mediator.Send(command with { UserId = id }, ct));

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:guid}/toggle-active")]
    public async Task<IActionResult> ToggleActive(Guid id, CancellationToken ct) =>
        Ok(await Mediator.Send(new ToggleUserActiveCommand(id), ct));
}
