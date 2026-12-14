using Microsoft.EntityFrameworkCore;
using OpsPulse.Application.Abstractions.Persistence;
using OpsPulse.Domain.Entities;

namespace OpsPulse.Api.Authentication;

public sealed class DemoUserSeeder
{
    private readonly IApplicationDbContext _dbContext;
    private readonly IConfiguration _configuration;

    public DemoUserSeeder(
        IApplicationDbContext dbContext,
        IConfiguration configuration)
    {
        _dbContext = dbContext;
        _configuration = configuration;
    }

    public async Task SeedAsync(
        CancellationToken cancellationToken = default)
    {
        var demoUsers = new[]
        {
            (
                _configuration["DemoUsers:Viewer:Username"],
                _configuration["DemoUsers:Viewer:Password"],
                "Viewer"
            ),
            (
                _configuration["DemoUsers:Engineer:Username"],
                _configuration["DemoUsers:Engineer:Password"],
                "Engineer"
            ),
            (
                _configuration["DemoUsers:Admin:Username"],
                _configuration["DemoUsers:Admin:Password"],
                "Admin"
            )
        };

        foreach (var (username, password, role) in demoUsers)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    $"Demo user configuration is missing for role {role}.");
            }

            var exists = await _dbContext.Users.AnyAsync(
                x => x.Username.ToLower() == username.ToLower(),
                cancellationToken);

            if (exists)
                continue;

            _dbContext.Users.Add(User.Create(
                username,
                PasswordHasher.Hash(password),
                role));
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
