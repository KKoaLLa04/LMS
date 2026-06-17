using LMS.Application.DTOs.Auth;
using LMS.Domain.Enums;

namespace LMS.Application.Common.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(string fullName, string email, string password, string role, CancellationToken ct = default);
    Task<AuthResponse> LoginAsync(string email, string password, CancellationToken ct = default);
    Task<AuthResponse> RefreshTokenAsync(string refreshToken, CancellationToken ct = default);
    Task<bool> LogoutAsync(string refreshToken, CancellationToken ct = default);
    Task SendEmailVerificationAsync(Guid userId, CancellationToken ct = default);
    Task<bool> VerifyEmailOtpAsync(Guid userId, string otpCode, CancellationToken ct = default);
    Task SendPasswordResetAsync(string email, CancellationToken ct = default);
    Task<bool> ResetPasswordAsync(string email, string token, string newPassword, CancellationToken ct = default);
    Task<bool> ChangePasswordAsync(Guid userId, string currentPassword, string newPassword, CancellationToken ct = default);
    Task<AuthResponse> OAuthLoginAsync(OAuthProvider provider, string providerUserId, string email, string fullName, CancellationToken ct = default);
}
