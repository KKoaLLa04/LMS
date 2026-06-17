using System.Security.Cryptography;
using AutoMapper;
using LMS.Application.Common.Interfaces;
using LMS.Application.DTOs.Auth;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LMS.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly IApplicationDbContext _context;
    private readonly IJwtService _jwtService;
    private readonly IEmailService _emailService;
    private readonly IMapper _mapper;

    public AuthService(IApplicationDbContext context, IJwtService jwtService, IEmailService emailService, IMapper mapper)
    {
        _context = context;
        _jwtService = jwtService;
        _emailService = emailService;
        _mapper = mapper;
    }

    public async Task<AuthResponse> RegisterAsync(string fullName, string email, string password, string role, CancellationToken ct = default)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail, ct);
        if (existingUser is not null)
            throw new InvalidOperationException("Email is already registered.");

        var user = new User
        {
            Id = Guid.NewGuid(),
            FullName = fullName.Trim(),
            Email = normalizedEmail,
            PasswordHash = HashPassword(password),
            Role = Enum.TryParse<UserRole>(role, true, out var parsedRole) ? parsedRole : UserRole.Student,
            AvatarUrl = $"https://ui-avatars.com/api/?name={Uri.EscapeDataString(fullName.Trim())}&background=6366f1&color=fff",
            IsActive = true,
            IsEmailVerified = false,
            CreatedAt = DateTime.UtcNow
        };

        var (refreshToken, refreshExpiresAt) = _jwtService.GenerateRefreshToken();
        user.RefreshTokens.Add(new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = refreshToken,
            ExpiresAt = refreshExpiresAt,
            IsRevoked = false,
            CreatedAt = DateTime.UtcNow
        });

        _context.Users.Add(user);
        await _context.SaveChangesAsync(ct);

        // Send OTP async (fire & forget in background)
        _ = SendEmailVerificationAsync(user.Id, CancellationToken.None);

        return new AuthResponse(
            _jwtService.GenerateAccessToken(user),
            refreshToken,
            refreshExpiresAt,
            _mapper.Map<AuthUserDto>(user));
    }

    public async Task<AuthResponse> LoginAsync(string email, string password, CancellationToken ct = default)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail, ct);
        if (user is null || !user.IsActive)
            throw new UnauthorizedAccessException("Invalid credentials.");

        if (!VerifyPassword(password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid credentials.");

        var (refreshToken, refreshExpiresAt) = _jwtService.GenerateRefreshToken();
        _context.RefreshTokens.Add(new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = refreshToken,
            ExpiresAt = refreshExpiresAt,
            IsRevoked = false,
            CreatedAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync(ct);

        return new AuthResponse(
            _jwtService.GenerateAccessToken(user),
            refreshToken,
            refreshExpiresAt,
            _mapper.Map<AuthUserDto>(user));
    }

    public async Task<AuthResponse> RefreshTokenAsync(string refreshToken, CancellationToken ct = default)
    {
        var tokenEntry = await _context.RefreshTokens
            .Include(rt => rt.User)
            .FirstOrDefaultAsync(rt => rt.Token == refreshToken && !rt.IsRevoked, ct);

        if (tokenEntry is null || tokenEntry.ExpiresAt <= DateTime.UtcNow)
            throw new UnauthorizedAccessException("Invalid refresh token.");

        tokenEntry.IsRevoked = true;

        var (newRefreshToken, newRefreshExpiresAt) = _jwtService.GenerateRefreshToken();
        _context.RefreshTokens.Add(new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = tokenEntry.UserId,
            Token = newRefreshToken,
            ExpiresAt = newRefreshExpiresAt,
            IsRevoked = false,
            CreatedAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync(ct);

        return new AuthResponse(
            _jwtService.GenerateAccessToken(tokenEntry.User),
            newRefreshToken,
            newRefreshExpiresAt,
            _mapper.Map<AuthUserDto>(tokenEntry.User));
    }

    public async Task<bool> LogoutAsync(string refreshToken, CancellationToken ct = default)
    {
        var tokenEntry = await _context.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.Token == refreshToken && !rt.IsRevoked, ct);

        if (tokenEntry is null)
            return false;

        tokenEntry.IsRevoked = true;
        await _context.SaveChangesAsync(ct);
        return true;
    }

    public async Task SendEmailVerificationAsync(Guid userId, CancellationToken ct = default)
    {
        var user = await _context.Users.FindAsync(new object[] { userId }, ct)
            ?? throw new KeyNotFoundException("User not found.");

        if (user.IsEmailVerified)
            return;

        var otp = GenerateOtp();
        user.OtpCode = otp;
        user.OtpExpiresAt = DateTime.UtcNow.AddMinutes(10);
        await _context.SaveChangesAsync(ct);

        var body = $@"
            <h2>Xác thực email LMS</h2>
            <p>Chào {user.FullName},</p>
            <p>Mã xác thực của bạn là: <strong style='font-size:24px;letter-spacing:4px;'>{otp}</strong></p>
            <p>Mã có hiệu lực trong 10 phút.</p>
            <p>Nếu bạn không yêu cầu điều này, hãy bỏ qua email này.</p>";

        await _emailService.SendAsync(user.Email, "Xác thực email - LMS", body, ct);
    }

    public async Task<bool> VerifyEmailOtpAsync(Guid userId, string otpCode, CancellationToken ct = default)
    {
        var user = await _context.Users.FindAsync(new object[] { userId }, ct)
            ?? throw new KeyNotFoundException("User not found.");

        if (user.IsEmailVerified)
            return true;

        if (user.OtpCode != otpCode || user.OtpExpiresAt < DateTime.UtcNow)
            return false;

        user.IsEmailVerified = true;
        user.OtpCode = null;
        user.OtpExpiresAt = null;
        await _context.SaveChangesAsync(ct);
        return true;
    }

    public async Task SendPasswordResetAsync(string email, CancellationToken ct = default)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail, ct);
        if (user is null)
            return; // Don't reveal if email exists

        var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
            .Replace("+", "-").Replace("/", "_").Replace("=", "");

        user.PasswordResetToken = token;
        user.PasswordResetExpiresAt = DateTime.UtcNow.AddHours(1);
        await _context.SaveChangesAsync(ct);

        var resetLink = $"http://localhost:4200/auth/reset-password?email={Uri.EscapeDataString(user.Email)}&token={token}";
        var body = $@"
            <h2>Đặt lại mật khẩu LMS</h2>
            <p>Chào {user.FullName},</p>
            <p>Bạn đã yêu cầu đặt lại mật khẩu. Nhấn vào link bên dưới để tiếp tục:</p>
            <p><a href='{resetLink}' style='background:#6366f1;color:#fff;padding:10px 20px;text-decoration:none;border-radius:4px;'>Đặt lại mật khẩu</a></p>
            <p>Link có hiệu lực trong 1 giờ.</p>
            <p>Nếu bạn không yêu cầu, hãy bỏ qua email này.</p>";

        await _emailService.SendAsync(user.Email, "Đặt lại mật khẩu - LMS", body, ct);
    }

    public async Task<bool> ResetPasswordAsync(string email, string token, string newPassword, CancellationToken ct = default)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail, ct);

        if (user is null || user.PasswordResetToken != token || user.PasswordResetExpiresAt < DateTime.UtcNow)
            return false;

        user.PasswordHash = HashPassword(newPassword);
        user.PasswordResetToken = null;
        user.PasswordResetExpiresAt = null;
        await _context.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> ChangePasswordAsync(Guid userId, string currentPassword, string newPassword, CancellationToken ct = default)
    {
        var user = await _context.Users.FindAsync(new object[] { userId }, ct)
            ?? throw new KeyNotFoundException("User not found.");

        if (!VerifyPassword(currentPassword, user.PasswordHash))
            return false;

        user.PasswordHash = HashPassword(newPassword);
        await _context.SaveChangesAsync(ct);
        return true;
    }

    public async Task<AuthResponse> OAuthLoginAsync(OAuthProvider provider, string providerUserId, string email, string fullName, CancellationToken ct = default)
    {
        // Check existing OAuth account
        var oauthAccount = await _context.OAuthAccounts
            .Include(oa => oa.User)
            .FirstOrDefaultAsync(oa => oa.Provider == provider && oa.ProviderUserId == providerUserId, ct);

        User user;
        if (oauthAccount is not null)
        {
            user = oauthAccount.User;
        }
        else
        {
            // Try to link to existing user by email
            var normalizedEmail = email.Trim().ToLowerInvariant();
            user = await _context.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail, ct)
                ?? new User
                {
                    Id = Guid.NewGuid(),
                    FullName = fullName,
                    Email = normalizedEmail,
                    PasswordHash = string.Empty,
                    Role = UserRole.Student,
                    AvatarUrl = $"https://ui-avatars.com/api/?name={Uri.EscapeDataString(fullName)}&background=6366f1&color=fff",
                    IsActive = true,
                    IsEmailVerified = true,
                    CreatedAt = DateTime.UtcNow
                };

            if (user.Id == Guid.Empty || !await _context.Users.AnyAsync(u => u.Id == user.Id, ct))
                _context.Users.Add(user);

            _context.OAuthAccounts.Add(new OAuthAccount
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Provider = provider,
                ProviderUserId = providerUserId,
                ProviderEmail = email,
                CreatedAt = DateTime.UtcNow
            });
        }

        if (!user.IsActive)
            throw new UnauthorizedAccessException("Account is disabled.");

        var (refreshToken, refreshExpiresAt) = _jwtService.GenerateRefreshToken();
        _context.RefreshTokens.Add(new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = refreshToken,
            ExpiresAt = refreshExpiresAt,
            IsRevoked = false,
            CreatedAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync(ct);

        return new AuthResponse(
            _jwtService.GenerateAccessToken(user),
            refreshToken,
            refreshExpiresAt,
            _mapper.Map<AuthUserDto>(user));
    }

    private static string HashPassword(string password)
    {
        using var rng = RandomNumberGenerator.Create();
        var salt = new byte[16];
        rng.GetBytes(salt);
        using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100_000, HashAlgorithmName.SHA256);
        var hash = pbkdf2.GetBytes(32);
        return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    private static bool VerifyPassword(string password, string storedHash)
    {
        var segments = storedHash.Split('.', 2);
        if (segments.Length != 2)
            return false;

        try
        {
            var salt = Convert.FromBase64String(segments[0]);
            var expectedHash = Convert.FromBase64String(segments[1]);
            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100_000, HashAlgorithmName.SHA256);
            var actualHash = pbkdf2.GetBytes(32);
            return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }
        catch
        {
            return false;
        }
    }

    private static string GenerateOtp() =>
        Random.Shared.Next(100000, 999999).ToString();
}
