
using Microsoft.EntityFrameworkCore;
using OpsPulse.Application.Abstractions.Persistence;

namespace OpsPulse.Api.Authentication;

public sealed class DatabaseUserService : IUserService
{
    private readonly IApplicationDbContext _dbContext;

    public DatabaseUserService(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<DevUser?> ValidateCredentialsAsync(
        string username,
        string password,
        CancellationToken cancellationToken = default)
    {
        var normalizedUsername = username.Trim().ToLower();

        var user = await _dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Username.ToLower() == normalizedUsername
                     && x.IsActive,
                cancellationToken);

        if (user is null ||
            !PasswordHasher.Verify(password, user.PasswordHash))
        {
            return null;
        }

        return new DevUser(
            user.Id.ToString(),
            user.Username,
            user.PasswordHash,
            user.Role);
    }
}
