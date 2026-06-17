using LMS.Application.DTOs;
using LMS.Shared.Wrappers;
using MediatR;

namespace LMS.Application.Features.Organizations;

// Organization
public record GetAllOrganizationsQuery(string? Search, int Page = 1, int PageSize = 20)
    : IRequest<PaginatedResult<OrganizationDto>>;
public record GetOrganizationByIdQuery(Guid Id) : IRequest<OrganizationDto>;
public record CreateOrganizationCommand(string Name, string? Description, string? LogoUrl)
    : IRequest<OrganizationDto>;
public record UpdateOrganizationCommand(Guid Id, string Name, string? Description, string? LogoUrl, bool IsActive)
    : IRequest<OrganizationDto>;
public record DeleteOrganizationCommand(Guid Id) : IRequest<bool>;

// Department
public record GetDepartmentsByOrganizationQuery(Guid OrganizationId) : IRequest<List<DepartmentDto>>;
public record CreateDepartmentCommand(Guid OrganizationId, string Name, string? Description)
    : IRequest<DepartmentDto>;
public record UpdateDepartmentCommand(Guid Id, string Name, string? Description) : IRequest<DepartmentDto>;
public record DeleteDepartmentCommand(Guid Id) : IRequest<bool>;

// Classroom
public record GetClassroomsQuery(Guid? DepartmentId, string? Search, int Page = 1, int PageSize = 20)
    : IRequest<PaginatedResult<ClassroomDto>>;
public record GetClassroomByIdQuery(Guid Id) : IRequest<ClassroomDto>;
public record CreateClassroomCommand(Guid? DepartmentId, string Name, string? Description, string? Code)
    : IRequest<ClassroomDto>;
public record UpdateClassroomCommand(Guid Id, string Name, string? Description, string? Code, bool IsActive)
    : IRequest<ClassroomDto>;
public record DeleteClassroomCommand(Guid Id) : IRequest<bool>;

// ClassMember
public record GetClassMembersQuery(Guid ClassroomId) : IRequest<List<ClassMemberDto>>;
public record AddClassMemberCommand(Guid ClassroomId, Guid UserId, string Role = "Member")
    : IRequest<ClassMemberDto>;
public record RemoveClassMemberCommand(Guid ClassroomId, Guid UserId) : IRequest<bool>;
public record GetMyClassroomsQuery(Guid UserId) : IRequest<List<ClassroomDto>>;
