using Microsoft.EntityFrameworkCore;
using OpsPulse.Application.Abstractions.Persistence;

namespace OpsPulse.Application.Features.Incidents.Queries.GetIncidentActivities;

public sealed class GetIncidentActivitiesHandler
{
    private readonly IApplicationDbContext _dbContext;

    public GetIncidentActivitiesHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<IncidentActivityDto>?> HandleAsync(
        GetIncidentActivitiesQuery query,
        CancellationToken cancellationToken)
    {
        var incidentExists = await _dbContext.Incidents
            .AnyAsync(x => x.Id == query.IncidentId, cancellationToken);

        if (!incidentExists)
            return null;

        return await _dbContext.IncidentActivities
            .AsNoTracking()
            .Where(x => x.IncidentId == query.IncidentId)
            .OrderBy(x => x.OccurredAtUtc)
            .ThenBy(x => x.Id)
            .Select(x => new IncidentActivityDto(
                x.Id,
                x.IncidentId,
                x.Action,
                x.Details,
                x.Actor,
                x.OccurredAtUtc))
            .ToListAsync(cancellationToken);
    }
}