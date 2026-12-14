
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using OpsPulse.Application.Abstractions.Persistence;
using OpsPulse.Application.Features.Incidents.Events;
using OpsPulse.Domain.Entities;

namespace OpsPulse.Application.Features.Incidents.Commands.AssignIncident;

public sealed class AssignIncidentHandler
{
    private readonly IApplicationDbContext _dbContext;

    public AssignIncidentHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> HandleAsync(
        AssignIncidentCommand command,
        CancellationToken cancellationToken)
    {
        var incident = await _dbContext.Incidents
            .FirstOrDefaultAsync(
                x => x.Id == command.IncidentId,
                cancellationToken);

        if (incident is null)
            return false;

        var now = DateTimeOffset.UtcNow;

        var assigneeExists = await _dbContext.Users.AnyAsync(
            x => x.Username == command.Assignee.Trim()
                && x.IsActive
                && (x.Role == "Admin" || x.Role == "Engineer"),
            cancellationToken);

        if (!assigneeExists)
        {
            throw new InvalidOperationException(
                "The selected assignee does not exist or is inactive.");
        }

        incident.AssignTo(command.Assignee, now);

        _dbContext.IncidentActivities.Add(
            IncidentActivity.Create(
                incident.Id,
                "Assigned",
                $"Incident assigned to {command.Assignee.Trim()}.",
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
