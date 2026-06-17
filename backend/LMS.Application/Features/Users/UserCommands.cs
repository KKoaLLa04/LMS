using LMS.Application.DTOs;
using LMS.Application.DTOs.Auth;
using MediatR;

namespace LMS.Application.Features.Users;

public record GetAllUsersQuery(string? Search, string? Role, int Page = 1, int PageSize = 20)
    : IRequest<LMS.Shared.Wrappers.PaginatedResult<UserListDto>>;

public record GetUserByIdQuery(Guid UserId) : IRequest<UserDetailDto>;

public record UpdateUserRoleCommand(Guid UserId, string Role) : IRequest<UserListDto>;

public record ToggleUserActiveCommand(Guid UserId) : IRequest<UserListDto>;

public record GetMyProfileQuery(Guid UserId) : IRequest<UserDetailDto>;

public record UpdateMyProfileCommand(
    Guid UserId, string FullName, string? Bio, string? PhoneNumber,
    DateTime? DateOfBirth, string? AvatarUrl) : IRequest<UserDetailDto>;

public record ChangePasswordCommand(Guid UserId, string CurrentPassword, string NewPassword)
    : IRequest<bool>;

public record SendEmailVerificationCommand(Guid UserId) : IRequest<bool>;

public record VerifyEmailOtpCommand(Guid UserId, string OtpCode) : IRequest<bool>;

public record ForgotPasswordCommand(string Email) : IRequest<bool>;

public record ResetPasswordCommand(string Email, string Token, string NewPassword)
    : IRequest<bool>;
