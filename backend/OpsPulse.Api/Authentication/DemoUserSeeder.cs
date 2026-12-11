
using Microsoft.EntityFrameworkCore;
using OpsPulse.Application.Abstractions.Persistence;
using OpsPulse.Domain.Entities;

namespace OpsPulse.Api.Authentication;

public sealed class DemoUserSeeder
{
    private readonly IApplicationDbContext _dbContext;

    public DemoUserSeeder(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task SeedAsync(
        CancellationToken cancellationToken = default)
    {
        var demoUsers = new[]
        {
            ("opsadmin", "Admin"),
            ("opsadmin2", "Admin"),

            ("opsengineer", "Engineer"),
            ("arun.kumar", "Engineer"),
            ("priya.sharma", "Engineer"),
            ("rahul.verma", "Engineer"),
            ("meera.krishnan", "Engineer"),
            ("vijay.r", "Engineer"),
            ("ananya.s", "Engineer"),
            ("karthik.m", "Engineer"),
            ("divya.p", "Engineer"),
            ("sanjay.k", "Engineer"),

            ("opsviewer", "Viewer"),
            ("support.viewer", "Viewer")
        };

        foreach (var (username, role) in demoUsers)
        {
            var exists = await _dbContext.Users.AnyAsync(
                x => x.Username.ToLower() == username.ToLower(),
                cancellationToken);

            if (exists)
                continue;

            // Demo-only password. Replace before production use.
            var password = "Demo@123";

            _dbContext.Users.Add(User.Create(
                username,
                PasswordHasher.Hash(password),
                role));
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
