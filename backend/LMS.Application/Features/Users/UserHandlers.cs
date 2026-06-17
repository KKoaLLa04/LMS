using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using LMS.Application.Common.Interfaces;
using LMS.Application.DTOs;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using LMS.Shared.Wrappers;

namespace LMS.Application.Features.Users;

public class GetAllUsersHandler : IRequestHandler<GetAllUsersQuery, PaginatedResult<UserListDto>>
{
    private readonly IApplicationDbContext _ctx;
    private readonly IMapper _mapper;

    public GetAllUsersHandler(IApplicationDbContext ctx, IMapper mapper)
    {
        _ctx = ctx;
        _mapper = mapper;
    }

    public async Task<PaginatedResult<UserListDto>> Handle(GetAllUsersQuery request, CancellationToken ct)
    {
        var query = _ctx.Users.AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var s = request.Search.ToLower();
            query = query.Where(u => u.FullName.ToLower().Contains(s) || u.Email.ToLower().Contains(s));
        }

        if (!string.IsNullOrWhiteSpace(request.Role) && Enum.TryParse<UserRole>(request.Role, true, out var role))
            query = query.Where(u => u.Role == role);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(u => u.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(u => new UserListDto(
                u.Id, u.FullName, u.Email, u.Role.ToString(),
                u.AvatarUrl, u.IsActive, u.IsEmailVerified, u.CreatedAt))
            .ToListAsync(ct);

        return new PaginatedResult<UserListDto> { Items = items, TotalCount = total, Page = request.Page, PageSize = request.PageSize };
    }
}

public class GetUserByIdHandler : IRequestHandler<GetUserByIdQuery, UserDetailDto>
{
    private readonly IApplicationDbContext _ctx;

    public GetUserByIdHandler(IApplicationDbContext ctx) => _ctx = ctx;

    public async Task<UserDetailDto> Handle(GetUserByIdQuery request, CancellationToken ct)
    {
        var user = await _ctx.Users
            .Include(u => u.Profile)
            .FirstOrDefaultAsync(u => u.Id == request.UserId, ct)
            ?? throw new KeyNotFoundException("User not found.");

        return new UserDetailDto(
            user.Id, user.FullName, user.Email, user.Role.ToString(),
            user.AvatarUrl, user.IsActive, user.IsEmailVerified, user.CreatedAt,
            user.Profile?.Bio, user.Profile?.PhoneNumber, user.Profile?.DateOfBirth);
    }
}

public class UpdateUserRoleHandler : IRequestHandler<UpdateUserRoleCommand, UserListDto>
{
    private readonly IApplicationDbContext _ctx;

    public UpdateUserRoleHandler(IApplicationDbContext ctx) => _ctx = ctx;

    public async Task<UserListDto> Handle(UpdateUserRoleCommand request, CancellationToken ct)
    {
        var user = await _ctx.Users.FindAsync(new object[] { request.UserId }, ct)
            ?? throw new KeyNotFoundException("User not found.");

        if (!Enum.TryParse<UserRole>(request.Role, true, out var role))
            throw new InvalidOperationException($"Invalid role: {request.Role}");

        user.Role = role;
        await _ctx.SaveChangesAsync(ct);

        return new UserListDto(user.Id, user.FullName, user.Email, user.Role.ToString(),
            user.AvatarUrl, user.IsActive, user.IsEmailVerified, user.CreatedAt);
    }
}

public class ToggleUserActiveHandler : IRequestHandler<ToggleUserActiveCommand, UserListDto>
{
    private readonly IApplicationDbContext _ctx;

    public ToggleUserActiveHandler(IApplicationDbContext ctx) => _ctx = ctx;

    public async Task<UserListDto> Handle(ToggleUserActiveCommand request, CancellationToken ct)
    {
        var user = await _ctx.Users.FindAsync(new object[] { request.UserId }, ct)
            ?? throw new KeyNotFoundException("User not found.");

        user.IsActive = !user.IsActive;
        await _ctx.SaveChangesAsync(ct);

        return new UserListDto(user.Id, user.FullName, user.Email, user.Role.ToString(),
            user.AvatarUrl, user.IsActive, user.IsEmailVerified, user.CreatedAt);
    }
}

public class GetMyProfileHandler : IRequestHandler<GetMyProfileQuery, UserDetailDto>
{
    private readonly IApplicationDbContext _ctx;

    public GetMyProfileHandler(IApplicationDbContext ctx) => _ctx = ctx;

    public async Task<UserDetailDto> Handle(GetMyProfileQuery request, CancellationToken ct)
    {
        var user = await _ctx.Users
            .Include(u => u.Profile)
            .FirstOrDefaultAsync(u => u.Id == request.UserId, ct)
            ?? throw new KeyNotFoundException("User not found.");

        return new UserDetailDto(
            user.Id, user.FullName, user.Email, user.Role.ToString(),
            user.AvatarUrl, user.IsActive, user.IsEmailVerified, user.CreatedAt,
            user.Profile?.Bio, user.Profile?.PhoneNumber, user.Profile?.DateOfBirth);
    }
}

public class UpdateMyProfileHandler : IRequestHandler<UpdateMyProfileCommand, UserDetailDto>
{
    private readonly IApplicationDbContext _ctx;

    public UpdateMyProfileHandler(IApplicationDbContext ctx) => _ctx = ctx;

    public async Task<UserDetailDto> Handle(UpdateMyProfileCommand request, CancellationToken ct)
    {
        var user = await _ctx.Users
            .Include(u => u.Profile)
            .FirstOrDefaultAsync(u => u.Id == request.UserId, ct)
            ?? throw new KeyNotFoundException("User not found.");

        user.FullName = request.FullName.Trim();
        if (!string.IsNullOrEmpty(request.AvatarUrl))
            user.AvatarUrl = request.AvatarUrl;

        if (user.Profile is null)
        {
            user.Profile = new UserProfile
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                CreatedAt = DateTime.UtcNow
            };
        }

        user.Profile.Bio = request.Bio ?? user.Profile.Bio;
        user.Profile.PhoneNumber = request.PhoneNumber ?? user.Profile.PhoneNumber;
        user.Profile.DateOfBirth = request.DateOfBirth ?? user.Profile.DateOfBirth;

        await _ctx.SaveChangesAsync(ct);

        return new UserDetailDto(
            user.Id, user.FullName, user.Email, user.Role.ToString(),
            user.AvatarUrl, user.IsActive, user.IsEmailVerified, user.CreatedAt,
            user.Profile.Bio, user.Profile.PhoneNumber, user.Profile.DateOfBirth);
    }
}

public class ChangePasswordHandler : IRequestHandler<ChangePasswordCommand, bool>
{
    private readonly IAuthService _authService;

    public ChangePasswordHandler(IAuthService authService) => _authService = authService;

    public Task<bool> Handle(ChangePasswordCommand request, CancellationToken ct) =>
        _authService.ChangePasswordAsync(request.UserId, request.CurrentPassword, request.NewPassword, ct);
}

public class SendEmailVerificationHandler : IRequestHandler<SendEmailVerificationCommand, bool>
{
    private readonly IAuthService _authService;

    public SendEmailVerificationHandler(IAuthService authService) => _authService = authService;

    public async Task<bool> Handle(SendEmailVerificationCommand request, CancellationToken ct)
    {
        await _authService.SendEmailVerificationAsync(request.UserId, ct);
        return true;
    }
}

public class VerifyEmailOtpHandler : IRequestHandler<VerifyEmailOtpCommand, bool>
{
    private readonly IAuthService _authService;

    public VerifyEmailOtpHandler(IAuthService authService) => _authService = authService;

    public Task<bool> Handle(VerifyEmailOtpCommand request, CancellationToken ct) =>
        _authService.VerifyEmailOtpAsync(request.UserId, request.OtpCode, ct);
}

public class ForgotPasswordHandler : IRequestHandler<ForgotPasswordCommand, bool>
{
    private readonly IAuthService _authService;

    public ForgotPasswordHandler(IAuthService authService) => _authService = authService;

    public Task<bool> Handle(ForgotPasswordCommand request, CancellationToken ct) =>
        _authService.SendPasswordResetAsync(request.Email, ct).ContinueWith(_ => true, ct);
}

public class ResetPasswordHandler : IRequestHandler<ResetPasswordCommand, bool>
{
    private readonly IAuthService _authService;

    public ResetPasswordHandler(IAuthService authService) => _authService = authService;

    public Task<bool> Handle(ResetPasswordCommand request, CancellationToken ct) =>
        _authService.ResetPasswordAsync(request.Email, request.Token, request.NewPassword, ct);
}
