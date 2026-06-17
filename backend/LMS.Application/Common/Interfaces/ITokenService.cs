namespace LMS.Application.Common.Interfaces;

public interface ITokenService
{
    string GenerateToken(Guid userId, string email, string role);
}
