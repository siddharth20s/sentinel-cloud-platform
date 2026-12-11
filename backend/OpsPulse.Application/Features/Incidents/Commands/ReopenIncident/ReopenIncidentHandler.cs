
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using OpsPulse.Application.Abstractions.Persistence;
using OpsPulse.Application.Features.Incidents.Events;
using OpsPulse.Domain.Entities;

namespace OpsPulse.Application.Features.Incidents.Commands.ReopenIncident;

public sealed class ReopenIncidentHandler
{
    private readonly IApplicationDbContext _dbContext;

    public ReopenIncidentHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> HandleAsync(
        ReopenIncidentCommand command,
        CancellationToken cancellationToken)
    {
        var incident = await _dbContext.Incidents
            .FirstOrDefaultAsync(
                x => x.Id == command.IncidentId,
                cancellationToken);

        if (incident is null)
            return false;

        var now = DateTimeOffset.UtcNow;

        incident.Reopen(now);

        _dbContext.IncidentActivities.Add(
            IncidentActivity.Create(
                incident.Id,
                "Reopened",
                "Incident reopened.",
                "System",
                now));

        var incidentEvent = new IncidentChangedEvent(
            incident.Id,
            incident.Title,
            incident.ServiceName,
            incident.Severity,
            incident.Status,
            incident.OccurrenceCount,
            incident.AssignedTo ?? string.Empty,
            incident.UpdatedAtUtc);

        var outboxMessage = OutboxMessage.Create(
            nameof(IncidentChangedEvent),
            JsonSerializer.Serialize(incidentEvent),
            now);

        _dbContext.OutboxMessages.Add(outboxMessage);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }
}
