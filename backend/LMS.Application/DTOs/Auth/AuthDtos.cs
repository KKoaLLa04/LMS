using LMS.Domain.Enums;

namespace LMS.Application.DTOs.Auth;

public record RegisterRequest(string Email, string Password, string FullName, string Role);
public record LoginRequest(string Email, string Password);
public record AuthUserDto(Guid Id, string Email, string FullName, string Role, string AvatarUrl, bool IsEmailVerified);
public record AuthResponse(string AccessToken, string RefreshToken, DateTime ExpiresAt, AuthUserDto User);
