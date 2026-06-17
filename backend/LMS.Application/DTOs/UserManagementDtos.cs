using LMS.Domain.Enums;

namespace LMS.Application.DTOs;

public record UserListDto(
    Guid Id, string FullName, string Email, string Role, string AvatarUrl,
    bool IsActive, bool IsEmailVerified, DateTime CreatedAt);

public record UserDetailDto(
    Guid Id, string FullName, string Email, string Role, string AvatarUrl,
    bool IsActive, bool IsEmailVerified, DateTime CreatedAt,
    string? Bio, string? PhoneNumber, DateTime? DateOfBirth);

public record UpdateProfileRequest(
    string FullName, string? Bio, string? PhoneNumber, DateTime? DateOfBirth, string? AvatarUrl);

public record ChangePasswordRequest(string CurrentPassword, string NewPassword);

public record UpdateUserRoleRequest(string Role);

public record OrganizationDto(
    Guid Id, string Name, string? Description, string? LogoUrl, bool IsActive, DateTime CreatedAt,
    int DepartmentCount);

public record DepartmentDto(
    Guid Id, Guid OrganizationId, string OrganizationName, string Name, string? Description,
    DateTime CreatedAt, int ClassroomCount);

public record ClassroomDto(
    Guid Id, Guid? DepartmentId, string? DepartmentName, string Name, string? Description,
    string? Code, bool IsActive, DateTime CreatedAt, int MemberCount);

public record ClassMemberDto(
    Guid Id, Guid ClassroomId, Guid UserId, string UserFullName, string UserEmail,
    string UserAvatarUrl, string Role, DateTime JoinedAt);

public record CreateOrganizationRequest(string Name, string? Description, string? LogoUrl);
public record UpdateOrganizationRequest(string Name, string? Description, string? LogoUrl, bool IsActive);
public record CreateDepartmentRequest(Guid OrganizationId, string Name, string? Description);
public record UpdateDepartmentRequest(string Name, string? Description);
public record CreateClassroomRequest(Guid? DepartmentId, string Name, string? Description, string? Code);
public record UpdateClassroomRequest(string Name, string? Description, string? Code, bool IsActive);
public record AddClassMemberRequest(Guid UserId, string Role = "Member");
