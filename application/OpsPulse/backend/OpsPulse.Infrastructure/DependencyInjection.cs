
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpsPulse.Application.Abstractions.Persistence;
using OpsPulse.Infrastructure.Persistence;

namespace OpsPulse.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("OpsPulse")
            ?? throw new InvalidOperationException(
                "OpsPulse connection string is missing.");

        services.AddDbContext<OpsPulseDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IApplicationDbContext>(provider =>
            provider.GetRequiredService<OpsPulseDbContext>());

        return services;
    }
}
