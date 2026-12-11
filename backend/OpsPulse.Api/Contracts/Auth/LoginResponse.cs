
namespace OpsPulse.Api.Contracts.Auth;

public sealed record LoginResponse(
    string AccessToken,
    string TokenType,
    int ExpiresInMinutes,
    string Username,
    string Role);
