using LMS.Domain.Entities;

namespace LMS.Application.Common.Interfaces;

public interface IJwtService
{
    string GenerateAccessToken(User user);
    (string token, DateTime expiresAt) GenerateRefreshToken();
}
