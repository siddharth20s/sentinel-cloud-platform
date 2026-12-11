
using Microsoft.EntityFrameworkCore;
using OpsPulse.Domain.Entities;

namespace OpsPulse.Application.Abstractions.Persistence;

public interface IApplicationDbContext
{
    DbSet<Incident> Incidents { get; }
    DbSet<IncidentActivity> IncidentActivities { get; }
    DbSet<OutboxMessage> OutboxMessages { get; }
    DbSet<User> Users { get; }

    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
