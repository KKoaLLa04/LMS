using AutoMapper;
using MediatR;
using LMS.Application.Common.Interfaces;
using LMS.Application.DTOs.Auth;
using LMS.Application.Features.Auth.Commands;
using LMS.Application.Features.Auth.Queries;
using LMS.Domain.Enums;

namespace LMS.Application.Features.Auth.Handlers;

public class LoginHandler : IRequestHandler<LoginCommand, AuthResponse>
{
    private readonly IAuthService _authService;

    public LoginHandler(IAuthService authService) => _authService = authService;

    public Task<AuthResponse> Handle(LoginCommand request, CancellationToken ct) =>
        _authService.LoginAsync(request.Email, request.Password, ct);
}

public class RegisterHandler : IRequestHandler<RegisterCommand, AuthResponse>
{
    private readonly IAuthService _authService;

    public RegisterHandler(IAuthService authService) => _authService = authService;

    public Task<AuthResponse> Handle(RegisterCommand request, CancellationToken ct) =>
        _authService.RegisterAsync(request.FullName, request.Email, request.Password, request.Role, ct);
}

public class RefreshTokenHandler : IRequestHandler<RefreshTokenCommand, AuthResponse>
{
    private readonly IAuthService _authService;

    public RefreshTokenHandler(IAuthService authService) => _authService = authService;

    public Task<AuthResponse> Handle(RefreshTokenCommand request, CancellationToken ct) =>
        _authService.RefreshTokenAsync(request.RefreshToken, ct);
}

public class LogoutHandler : IRequestHandler<LogoutCommand, bool>
{
    private readonly IAuthService _authService;

    public LogoutHandler(IAuthService authService) => _authService = authService;

    public Task<bool> Handle(LogoutCommand request, CancellationToken ct) =>
        _authService.LogoutAsync(request.RefreshToken, ct);
}

public class OAuthLoginHandler : IRequestHandler<OAuthLoginCommand, AuthResponse>
{
    private readonly IAuthService _authService;

    public OAuthLoginHandler(IAuthService authService) => _authService = authService;

    public Task<AuthResponse> Handle(OAuthLoginCommand request, CancellationToken ct) =>
        _authService.OAuthLoginAsync(request.Provider, request.ProviderUserId, request.Email, request.FullName, ct);
}

public class GetCurrentUserHandler : IRequestHandler<GetCurrentUserQuery, AuthUserDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetCurrentUserHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<AuthUserDto> Handle(GetCurrentUserQuery request, CancellationToken ct)
    {
        var user = await _context.Users.FindAsync(new object[] { request.UserId }, ct);
        if (user is null)
            throw new UnauthorizedAccessException("User not found.");

        return _mapper.Map<AuthUserDto>(user);
    }
}
