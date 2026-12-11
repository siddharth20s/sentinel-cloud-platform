
using Microsoft.EntityFrameworkCore;
using OpsPulse.Application.Abstractions.Persistence;
using OpsPulse.Domain.Entities;

namespace OpsPulse.Infrastructure.Persistence;

public sealed class OpsPulseDbContext : DbContext, IApplicationDbContext
{
    public OpsPulseDbContext(
        DbContextOptions<OpsPulseDbContext> options)
        : base(options)
    {
    }

    public DbSet<Incident> Incidents => Set<Incident>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();
    public DbSet<IncidentActivity> IncidentActivities => Set<IncidentActivity>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(OpsPulseDbContext).Assembly);
    }
}
