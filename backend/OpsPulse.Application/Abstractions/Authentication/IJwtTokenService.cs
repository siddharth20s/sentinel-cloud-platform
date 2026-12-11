
namespace OpsPulse.Application.Abstractions.Authentication;

public interface IJwtTokenService
{
    string GenerateToken(
        string userId,
        string username,
        string role);
}
