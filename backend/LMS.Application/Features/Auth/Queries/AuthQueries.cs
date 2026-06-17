using MediatR;
using LMS.Application.DTOs.Auth;

namespace LMS.Application.Features.Auth.Queries;

public record GetCurrentUserQuery(Guid UserId) : IRequest<AuthUserDto>;
