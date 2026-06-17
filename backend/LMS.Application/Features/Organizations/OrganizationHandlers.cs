using MediatR;
using Microsoft.EntityFrameworkCore;
using LMS.Application.Common.Interfaces;
using LMS.Application.DTOs;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using LMS.Shared.Wrappers;

namespace LMS.Application.Features.Organizations;

public class GetAllOrganizationsHandler : IRequestHandler<GetAllOrganizationsQuery, PaginatedResult<OrganizationDto>>
{
    private readonly IApplicationDbContext _ctx;

    public GetAllOrganizationsHandler(IApplicationDbContext ctx) => _ctx = ctx;

    public async Task<PaginatedResult<OrganizationDto>> Handle(GetAllOrganizationsQuery request, CancellationToken ct)
    {
        var query = _ctx.Organizations.Include(o => o.Departments).AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var s = request.Search.ToLower();
            query = query.Where(o => o.Name.ToLower().Contains(s));
        }

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderBy(o => o.Name)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(o => new OrganizationDto(
                o.Id, o.Name, o.Description, o.LogoUrl, o.IsActive, o.CreatedAt,
                o.Departments.Count(d => !d.IsDeleted)))
            .ToListAsync(ct);

        return new PaginatedResult<OrganizationDto> { Items = items, TotalCount = total, Page = request.Page, PageSize = request.PageSize };
    }
}

public class GetOrganizationByIdHandler : IRequestHandler<GetOrganizationByIdQuery, OrganizationDto>
{
    private readonly IApplicationDbContext _ctx;

    public GetOrganizationByIdHandler(IApplicationDbContext ctx) => _ctx = ctx;

    public async Task<OrganizationDto> Handle(GetOrganizationByIdQuery request, CancellationToken ct)
    {
        var org = await _ctx.Organizations
            .Include(o => o.Departments)
            .FirstOrDefaultAsync(o => o.Id == request.Id, ct)
            ?? throw new KeyNotFoundException("Organization not found.");

        return new OrganizationDto(org.Id, org.Name, org.Description, org.LogoUrl, org.IsActive, org.CreatedAt,
            org.Departments.Count(d => !d.IsDeleted));
    }
}

public class CreateOrganizationHandler : IRequestHandler<CreateOrganizationCommand, OrganizationDto>
{
    private readonly IApplicationDbContext _ctx;

    public CreateOrganizationHandler(IApplicationDbContext ctx) => _ctx = ctx;

    public async Task<OrganizationDto> Handle(CreateOrganizationCommand request, CancellationToken ct)
    {
        var org = new Organization
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Description = request.Description,
            LogoUrl = request.LogoUrl,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _ctx.Organizations.Add(org);
        await _ctx.SaveChangesAsync(ct);

        return new OrganizationDto(org.Id, org.Name, org.Description, org.LogoUrl, org.IsActive, org.CreatedAt, 0);
    }
}

public class UpdateOrganizationHandler : IRequestHandler<UpdateOrganizationCommand, OrganizationDto>
{
    private readonly IApplicationDbContext _ctx;

    public UpdateOrganizationHandler(IApplicationDbContext ctx) => _ctx = ctx;

    public async Task<OrganizationDto> Handle(UpdateOrganizationCommand request, CancellationToken ct)
    {
        var org = await _ctx.Organizations
            .Include(o => o.Departments)
            .FirstOrDefaultAsync(o => o.Id == request.Id, ct)
            ?? throw new KeyNotFoundException("Organization not found.");

        org.Name = request.Name.Trim();
        org.Description = request.Description;
        org.LogoUrl = request.LogoUrl;
        org.IsActive = request.IsActive;

        await _ctx.SaveChangesAsync(ct);

        return new OrganizationDto(org.Id, org.Name, org.Description, org.LogoUrl, org.IsActive, org.CreatedAt,
            org.Departments.Count(d => !d.IsDeleted));
    }
}

public class DeleteOrganizationHandler : IRequestHandler<DeleteOrganizationCommand, bool>
{
    private readonly IApplicationDbContext _ctx;

    public DeleteOrganizationHandler(IApplicationDbContext ctx) => _ctx = ctx;

    public async Task<bool> Handle(DeleteOrganizationCommand request, CancellationToken ct)
    {
        var org = await _ctx.Organizations.FindAsync(new object[] { request.Id }, ct)
            ?? throw new KeyNotFoundException("Organization not found.");

        org.IsDeleted = true;
        await _ctx.SaveChangesAsync(ct);
        return true;
    }
}

public class GetDepartmentsByOrganizationHandler : IRequestHandler<GetDepartmentsByOrganizationQuery, List<DepartmentDto>>
{
    private readonly IApplicationDbContext _ctx;

    public GetDepartmentsByOrganizationHandler(IApplicationDbContext ctx) => _ctx = ctx;

    public async Task<List<DepartmentDto>> Handle(GetDepartmentsByOrganizationQuery request, CancellationToken ct) =>
        await _ctx.Departments
            .Include(d => d.Organization)
            .Include(d => d.Classrooms)
            .Where(d => d.OrganizationId == request.OrganizationId)
            .Select(d => new DepartmentDto(
                d.Id, d.OrganizationId, d.Organization.Name, d.Name, d.Description, d.CreatedAt,
                d.Classrooms.Count(c => !c.IsDeleted)))
            .ToListAsync(ct);
}

public class CreateDepartmentHandler : IRequestHandler<CreateDepartmentCommand, DepartmentDto>
{
    private readonly IApplicationDbContext _ctx;

    public CreateDepartmentHandler(IApplicationDbContext ctx) => _ctx = ctx;

    public async Task<DepartmentDto> Handle(CreateDepartmentCommand request, CancellationToken ct)
    {
        var org = await _ctx.Organizations.FindAsync(new object[] { request.OrganizationId }, ct)
            ?? throw new KeyNotFoundException("Organization not found.");

        var dept = new Department
        {
            Id = Guid.NewGuid(),
            OrganizationId = request.OrganizationId,
            Name = request.Name.Trim(),
            Description = request.Description,
            CreatedAt = DateTime.UtcNow
        };

        _ctx.Departments.Add(dept);
        await _ctx.SaveChangesAsync(ct);

        return new DepartmentDto(dept.Id, dept.OrganizationId, org.Name, dept.Name, dept.Description, dept.CreatedAt, 0);
    }
}

public class UpdateDepartmentHandler : IRequestHandler<UpdateDepartmentCommand, DepartmentDto>
{
    private readonly IApplicationDbContext _ctx;

    public UpdateDepartmentHandler(IApplicationDbContext ctx) => _ctx = ctx;

    public async Task<DepartmentDto> Handle(UpdateDepartmentCommand request, CancellationToken ct)
    {
        var dept = await _ctx.Departments
            .Include(d => d.Organization)
            .Include(d => d.Classrooms)
            .FirstOrDefaultAsync(d => d.Id == request.Id, ct)
            ?? throw new KeyNotFoundException("Department not found.");

        dept.Name = request.Name.Trim();
        dept.Description = request.Description;

        await _ctx.SaveChangesAsync(ct);

        return new DepartmentDto(dept.Id, dept.OrganizationId, dept.Organization.Name, dept.Name, dept.Description,
            dept.CreatedAt, dept.Classrooms.Count(c => !c.IsDeleted));
    }
}

public class DeleteDepartmentHandler : IRequestHandler<DeleteDepartmentCommand, bool>
{
    private readonly IApplicationDbContext _ctx;

    public DeleteDepartmentHandler(IApplicationDbContext ctx) => _ctx = ctx;

    public async Task<bool> Handle(DeleteDepartmentCommand request, CancellationToken ct)
    {
        var dept = await _ctx.Departments.FindAsync(new object[] { request.Id }, ct)
            ?? throw new KeyNotFoundException("Department not found.");

        dept.IsDeleted = true;
        await _ctx.SaveChangesAsync(ct);
        return true;
    }
}

public class GetClassroomsHandler : IRequestHandler<GetClassroomsQuery, PaginatedResult<ClassroomDto>>
{
    private readonly IApplicationDbContext _ctx;

    public GetClassroomsHandler(IApplicationDbContext ctx) => _ctx = ctx;

    public async Task<PaginatedResult<ClassroomDto>> Handle(GetClassroomsQuery request, CancellationToken ct)
    {
        var query = _ctx.Classrooms
            .Include(c => c.Department)
            .Include(c => c.Members)
            .AsQueryable();

        if (request.DepartmentId.HasValue)
            query = query.Where(c => c.DepartmentId == request.DepartmentId);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var s = request.Search.ToLower();
            query = query.Where(c => c.Name.ToLower().Contains(s) || (c.Code != null && c.Code.ToLower().Contains(s)));
        }

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderBy(c => c.Name)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(c => new ClassroomDto(
                c.Id, c.DepartmentId, c.Department != null ? c.Department.Name : null,
                c.Name, c.Description, c.Code, c.IsActive, c.CreatedAt,
                c.Members.Count(m => !m.IsDeleted)))
            .ToListAsync(ct);

        return new PaginatedResult<ClassroomDto> { Items = items, TotalCount = total, Page = request.Page, PageSize = request.PageSize };
    }
}

public class GetClassroomByIdHandler : IRequestHandler<GetClassroomByIdQuery, ClassroomDto>
{
    private readonly IApplicationDbContext _ctx;

    public GetClassroomByIdHandler(IApplicationDbContext ctx) => _ctx = ctx;

    public async Task<ClassroomDto> Handle(GetClassroomByIdQuery request, CancellationToken ct)
    {
        var c = await _ctx.Classrooms
            .Include(x => x.Department)
            .Include(x => x.Members)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct)
            ?? throw new KeyNotFoundException("Classroom not found.");

        return new ClassroomDto(c.Id, c.DepartmentId, c.Department?.Name, c.Name, c.Description,
            c.Code, c.IsActive, c.CreatedAt, c.Members.Count(m => !m.IsDeleted));
    }
}

public class CreateClassroomHandler : IRequestHandler<CreateClassroomCommand, ClassroomDto>
{
    private readonly IApplicationDbContext _ctx;

    public CreateClassroomHandler(IApplicationDbContext ctx) => _ctx = ctx;

    public async Task<ClassroomDto> Handle(CreateClassroomCommand request, CancellationToken ct)
    {
        string? deptName = null;
        if (request.DepartmentId.HasValue)
        {
            var dept = await _ctx.Departments.FindAsync(new object[] { request.DepartmentId.Value }, ct)
                ?? throw new KeyNotFoundException("Department not found.");
            deptName = dept.Name;
        }

        var classroom = new Classroom
        {
            Id = Guid.NewGuid(),
            DepartmentId = request.DepartmentId,
            Name = request.Name.Trim(),
            Description = request.Description,
            Code = request.Code,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _ctx.Classrooms.Add(classroom);
        await _ctx.SaveChangesAsync(ct);

        return new ClassroomDto(classroom.Id, classroom.DepartmentId, deptName, classroom.Name,
            classroom.Description, classroom.Code, classroom.IsActive, classroom.CreatedAt, 0);
    }
}

public class UpdateClassroomHandler : IRequestHandler<UpdateClassroomCommand, ClassroomDto>
{
    private readonly IApplicationDbContext _ctx;

    public UpdateClassroomHandler(IApplicationDbContext ctx) => _ctx = ctx;

    public async Task<ClassroomDto> Handle(UpdateClassroomCommand request, CancellationToken ct)
    {
        var c = await _ctx.Classrooms
            .Include(x => x.Department)
            .Include(x => x.Members)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct)
            ?? throw new KeyNotFoundException("Classroom not found.");

        c.Name = request.Name.Trim();
        c.Description = request.Description;
        c.Code = request.Code;
        c.IsActive = request.IsActive;

        await _ctx.SaveChangesAsync(ct);

        return new ClassroomDto(c.Id, c.DepartmentId, c.Department?.Name, c.Name, c.Description,
            c.Code, c.IsActive, c.CreatedAt, c.Members.Count(m => !m.IsDeleted));
    }
}

public class DeleteClassroomHandler : IRequestHandler<DeleteClassroomCommand, bool>
{
    private readonly IApplicationDbContext _ctx;

    public DeleteClassroomHandler(IApplicationDbContext ctx) => _ctx = ctx;

    public async Task<bool> Handle(DeleteClassroomCommand request, CancellationToken ct)
    {
        var c = await _ctx.Classrooms.FindAsync(new object[] { request.Id }, ct)
            ?? throw new KeyNotFoundException("Classroom not found.");

        c.IsDeleted = true;
        await _ctx.SaveChangesAsync(ct);
        return true;
    }
}

public class GetClassMembersHandler : IRequestHandler<GetClassMembersQuery, List<ClassMemberDto>>
{
    private readonly IApplicationDbContext _ctx;

    public GetClassMembersHandler(IApplicationDbContext ctx) => _ctx = ctx;

    public async Task<List<ClassMemberDto>> Handle(GetClassMembersQuery request, CancellationToken ct) =>
        await _ctx.ClassMembers
            .Include(m => m.User)
            .Where(m => m.ClassroomId == request.ClassroomId)
            .Select(m => new ClassMemberDto(
                m.Id, m.ClassroomId, m.UserId, m.User.FullName, m.User.Email,
                m.User.AvatarUrl, m.Role.ToString(), m.JoinedAt))
            .ToListAsync(ct);
}

public class AddClassMemberHandler : IRequestHandler<AddClassMemberCommand, ClassMemberDto>
{
    private readonly IApplicationDbContext _ctx;

    public AddClassMemberHandler(IApplicationDbContext ctx) => _ctx = ctx;

    public async Task<ClassMemberDto> Handle(AddClassMemberCommand request, CancellationToken ct)
    {
        var exists = await _ctx.ClassMembers
            .AnyAsync(m => m.ClassroomId == request.ClassroomId && m.UserId == request.UserId, ct);
        if (exists)
            throw new InvalidOperationException("User is already a member of this classroom.");

        var user = await _ctx.Users.FindAsync(new object[] { request.UserId }, ct)
            ?? throw new KeyNotFoundException("User not found.");

        if (!Enum.TryParse<MemberRole>(request.Role, true, out var memberRole))
            memberRole = MemberRole.Member;

        var member = new ClassMember
        {
            Id = Guid.NewGuid(),
            ClassroomId = request.ClassroomId,
            UserId = request.UserId,
            Role = memberRole,
            JoinedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };

        _ctx.ClassMembers.Add(member);
        await _ctx.SaveChangesAsync(ct);

        return new ClassMemberDto(member.Id, member.ClassroomId, member.UserId,
            user.FullName, user.Email, user.AvatarUrl, member.Role.ToString(), member.JoinedAt);
    }
}

public class RemoveClassMemberHandler : IRequestHandler<RemoveClassMemberCommand, bool>
{
    private readonly IApplicationDbContext _ctx;

    public RemoveClassMemberHandler(IApplicationDbContext ctx) => _ctx = ctx;

    public async Task<bool> Handle(RemoveClassMemberCommand request, CancellationToken ct)
    {
        var member = await _ctx.ClassMembers
            .FirstOrDefaultAsync(m => m.ClassroomId == request.ClassroomId && m.UserId == request.UserId, ct)
            ?? throw new KeyNotFoundException("Member not found in this classroom.");

        member.IsDeleted = true;
        await _ctx.SaveChangesAsync(ct);
        return true;
    }
}

public class GetMyClassroomsHandler : IRequestHandler<GetMyClassroomsQuery, List<ClassroomDto>>
{
    private readonly IApplicationDbContext _ctx;

    public GetMyClassroomsHandler(IApplicationDbContext ctx) => _ctx = ctx;

    public async Task<List<ClassroomDto>> Handle(GetMyClassroomsQuery request, CancellationToken ct) =>
        await _ctx.ClassMembers
            .Include(m => m.Classroom).ThenInclude(c => c.Department)
            .Include(m => m.Classroom).ThenInclude(c => c.Members)
            .Where(m => m.UserId == request.UserId)
            .Select(m => new ClassroomDto(
                m.Classroom.Id, m.Classroom.DepartmentId,
                m.Classroom.Department != null ? m.Classroom.Department.Name : null,
                m.Classroom.Name, m.Classroom.Description, m.Classroom.Code,
                m.Classroom.IsActive, m.Classroom.CreatedAt,
                m.Classroom.Members.Count(x => !x.IsDeleted)))
            .ToListAsync(ct);
}
