using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LMS.Application.Features.Auth.Commands;
using LMS.Application.Features.Auth.Queries;
using LMS.Application.Features.Users;
using LMS.Shared.Extensions;

namespace LMS.API.Controllers;

public class AuthController : BaseApiController
{
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginCommand command, CancellationToken ct) =>
        Ok(await Mediator.Send(command, ct));

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterCommand command, CancellationToken ct) =>
        Ok(await Mediator.Send(command, ct));

    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenCommand command, CancellationToken ct) =>
        Ok(await Mediator.Send(command, ct));

    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromBody] LogoutCommand command, CancellationToken ct) =>
        Ok(await Mediator.Send(command, ct));

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me(CancellationToken ct) =>
        Ok(await Mediator.Send(new GetCurrentUserQuery(User.GetUserId()), ct));

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request, CancellationToken ct)
    {
        await Mediator.Send(new ForgotPasswordCommand(request.Email), ct);
        return Ok(new { message = "If the email exists, a reset link has been sent." });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request, CancellationToken ct)
    {
        var result = await Mediator.Send(new ResetPasswordCommand(request.Email, request.Token, request.NewPassword), ct);
        if (!result)
            return BadRequest(new { message = "Invalid or expired reset token." });
        return Ok(new { message = "Password reset successfully." });
    }

    // OAuth - redirect to provider
    [HttpGet("oauth/{provider}")]
    public IActionResult OAuthChallenge(string provider)
    {
        var scheme = provider.ToLower() switch
        {
            "google" => "Google",
            "microsoft" => "MicrosoftAccount",
            _ => null
        };

        if (scheme is null)
            return BadRequest(new { message = "Unsupported OAuth provider." });

        var callbackUrl = Url.Action("OAuthCallback", "Auth", new { provider }, Request.Scheme)!;
        var props = new AuthenticationProperties { RedirectUri = callbackUrl };
        return Challenge(props, scheme);
    }

    // OAuth callback - handled by the OAuthCallbackController
    [HttpGet("oauth/{provider}/callback")]
    public async Task<IActionResult> OAuthCallback(string provider, CancellationToken ct)
    {
        var result = await HttpContext.AuthenticateAsync("Cookies");
        if (!result.Succeeded)
            return Redirect($"{GetFrontendUrl()}/auth/login?error=oauth_failed");

        var claims = result.Principal?.Claims.ToList() ?? [];
        var email = claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.Email)?.Value ?? string.Empty;
        var name = claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.Name)?.Value ?? email;
        var providerUserId = claims.FirstOrDefault(c => c.Type == System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(providerUserId))
            return Redirect($"{GetFrontendUrl()}/auth/login?error=oauth_missing_data");

        var oauthProvider = provider.ToLower() == "google"
            ? LMS.Domain.Enums.OAuthProvider.Google
            : LMS.Domain.Enums.OAuthProvider.Microsoft;

        var authResponse = await Mediator.Send(
            new OAuthLoginCommand(oauthProvider, providerUserId, email, name), ct);

        var frontendUrl = GetFrontendUrl();
        return Redirect(
            $"{frontendUrl}/auth/callback?accessToken={authResponse.AccessToken}" +
            $"&refreshToken={authResponse.RefreshToken}" +
            $"&expiresAt={authResponse.ExpiresAt:O}");
    }

    private string GetFrontendUrl() =>
        HttpContext.RequestServices
            .GetRequiredService<IConfiguration>()["FrontendUrl"] ?? "http://localhost:4200";
}

public record ForgotPasswordRequest(string Email);
public record ResetPasswordRequest(string Email, string Token, string NewPassword);
