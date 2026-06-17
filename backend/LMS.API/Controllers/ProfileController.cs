using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LMS.Application.DTOs;
using LMS.Application.Features.Users;
using LMS.Application.Features.Organizations;
using LMS.Shared.Extensions;

namespace LMS.API.Controllers;

[Authorize]
public class ProfileController : BaseApiController
{
    [HttpGet]
    public async Task<IActionResult> GetMyProfile(CancellationToken ct) =>
        Ok(await Mediator.Send(new GetMyProfileQuery(User.GetUserId()), ct));

    [HttpPut]
    public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateProfileRequest request, CancellationToken ct) =>
        Ok(await Mediator.Send(new UpdateMyProfileCommand(
            User.GetUserId(), request.FullName, request.Bio, request.PhoneNumber,
            request.DateOfBirth, request.AvatarUrl), ct));

    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request, CancellationToken ct)
    {
        var result = await Mediator.Send(new ChangePasswordCommand(
            User.GetUserId(), request.CurrentPassword, request.NewPassword), ct);
        if (!result)
            return BadRequest(new { message = "Current password is incorrect." });
        return Ok(new { message = "Password changed successfully." });
    }

    [HttpPost("send-verification")]
    public async Task<IActionResult> SendVerification(CancellationToken ct)
    {
        await Mediator.Send(new SendEmailVerificationCommand(User.GetUserId()), ct);
        return Ok(new { message = "Verification email sent." });
    }

    [HttpPost("verify-email")]
    public async Task<IActionResult> VerifyEmail([FromBody] VerifyEmailRequest request, CancellationToken ct)
    {
        var result = await Mediator.Send(new VerifyEmailOtpCommand(User.GetUserId(), request.OtpCode), ct);
        if (!result)
            return BadRequest(new { message = "Invalid or expired OTP code." });
        return Ok(new { message = "Email verified successfully." });
    }

    [HttpGet("my-classrooms")]
    public async Task<IActionResult> GetMyClassrooms(CancellationToken ct) =>
        Ok(await Mediator.Send(new GetMyClassroomsQuery(User.GetUserId()), ct));
}

public record VerifyEmailRequest(string OtpCode);
