using LMS.Application.DTOs.Auth;
using LMS.Domain.Enums;
using MediatR;

namespace LMS.Application.Features.Auth.Commands;

public record LoginCommand(string Email, string Password) : IRequest<AuthResponse>;
public record RegisterCommand(string FullName, string Email, string Password, string Role = "Student") : IRequest<AuthResponse>;
public record RefreshTokenCommand(string RefreshToken) : IRequest<AuthResponse>;
public record LogoutCommand(string RefreshToken) : IRequest<bool>;
public record OAuthLoginCommand(OAuthProvider Provider, string ProviderUserId, string Email, string FullName)
    : IRequest<AuthResponse>;
