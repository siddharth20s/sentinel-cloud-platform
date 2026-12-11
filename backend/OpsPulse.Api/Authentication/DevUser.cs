
namespace OpsPulse.Api.Authentication;

public sealed record DevUser(
    string Id,
    string Username,
    string PasswordHash,
    string Role);
