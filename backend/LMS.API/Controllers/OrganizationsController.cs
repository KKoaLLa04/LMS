using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LMS.Application.DTOs;
using LMS.Application.Features.Organizations;

namespace LMS.API.Controllers;

[Authorize]
public class OrganizationsController : BaseApiController
{
    // Organizations
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 20,
        CancellationToken ct = default) =>
        Ok(await Mediator.Send(new GetAllOrganizationsQuery(search, page, pageSize), ct));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct) =>
        Ok(await Mediator.Send(new GetOrganizationByIdQuery(id), ct));

    [Authorize(Roles = "Admin,Manager")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrganizationRequest request, CancellationToken ct) =>
        Ok(await Mediator.Send(new CreateOrganizationCommand(request.Name, request.Description, request.LogoUrl), ct));

    [Authorize(Roles = "Admin,Manager")]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateOrganizationRequest request, CancellationToken ct) =>
        Ok(await Mediator.Send(new UpdateOrganizationCommand(id, request.Name, request.Description, request.LogoUrl, request.IsActive), ct));

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct) =>
        Ok(await Mediator.Send(new DeleteOrganizationCommand(id), ct));

    // Departments
    [HttpGet("{orgId:guid}/departments")]
    public async Task<IActionResult> GetDepartments(Guid orgId, CancellationToken ct) =>
        Ok(await Mediator.Send(new GetDepartmentsByOrganizationQuery(orgId), ct));

    [Authorize(Roles = "Admin,Manager")]
    [HttpPost("{orgId:guid}/departments")]
    public async Task<IActionResult> CreateDepartment(Guid orgId, [FromBody] CreateDepartmentRequest request, CancellationToken ct) =>
        Ok(await Mediator.Send(new CreateDepartmentCommand(orgId, request.Name, request.Description), ct));

    [Authorize(Roles = "Admin,Manager")]
    [HttpPut("departments/{id:guid}")]
    public async Task<IActionResult> UpdateDepartment(Guid id, [FromBody] UpdateDepartmentRequest request, CancellationToken ct) =>
        Ok(await Mediator.Send(new UpdateDepartmentCommand(id, request.Name, request.Description), ct));

    [Authorize(Roles = "Admin")]
    [HttpDelete("departments/{id:guid}")]
    public async Task<IActionResult> DeleteDepartment(Guid id, CancellationToken ct) =>
        Ok(await Mediator.Send(new DeleteDepartmentCommand(id), ct));
}
