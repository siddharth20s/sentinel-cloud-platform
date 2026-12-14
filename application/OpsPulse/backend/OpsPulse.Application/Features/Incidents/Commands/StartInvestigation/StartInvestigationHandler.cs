using Microsoft.EntityFrameworkCore;
using OpsPulse.Application.Abstractions.Persistence;
using OpsPulse.Domain.Entities;

namespace OpsPulse.Application.Features.Incidents.Commands.StartInvestigation;

public sealed class StartInvestigationHandler
{
    private readonly IApplicationDbContext _dbContext;

    public StartInvestigationHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> HandleAsync(
        StartInvestigationCommand command,
        CancellationToken cancellationToken)
    {
        var incident = await _dbContext.Incidents
            .FirstOrDefaultAsync(
                x => x.Id == command.IncidentId,
                cancellationToken);

        if (incident is null)
            return false;

        var now = DateTimeOffset.UtcNow;

        incident.StartInvestigation(now);

        _dbContext.IncidentActivities.Add(
            IncidentActivity.Create(
                incident.Id,
                "InvestigationStarted",
                "Investigation started.",
                "System",
                now));

        await _dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }
}