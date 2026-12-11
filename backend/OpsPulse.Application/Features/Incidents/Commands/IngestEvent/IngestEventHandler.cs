using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using OpsPulse.Application.Abstractions.Persistence;
using OpsPulse.Application.Features.Incidents.Events;
using OpsPulse.Domain.Entities;
using OpsPulse.Domain.Enums;

namespace OpsPulse.Application.Features.Incidents.Commands.IngestEvent;

public sealed class IngestEventHandler
{
    private readonly IApplicationDbContext _dbContext;

    public IngestEventHandler(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IngestEventResult> HandleAsync(IngestEventCommand command, CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        var occurredAt = command.OccurredAtUtc.ToUniversalTime();

        var incident = await _dbContext.Incidents.FirstOrDefaultAsync( x => x.ServiceName == command.ServiceName
                  && x.Fingerprint == command.Fingerprint
                  && x.Status != IncidentStatus.Resolved, cancellationToken);

        if (incident is not null)
        {
            incident.RecordOccurrence(command.Severity, occurredAt, now); 

            _dbContext.IncidentActivities.Add(
                IncidentActivity.Create(
                    incident.Id,
                    "EventCorrelated",
                    $"A new event was correlated. Severity: {command.Severity}. Occurrence count: {incident.OccurrenceCount}.",
                    "System",
                    now));

            AddOutboxMessage(incident, now);

            await _dbContext.SaveChangesAsync(cancellationToken);

            return new IngestEventResult(
                incident.Id,
                false,
                incident.OccurrenceCount,
                "Event correlated with an existing incident.");
        }

        var slaDuration = GetSlaDuration(command.Severity);

        var newIncident = Incident.Create(
            command.Title,
            command.Description,
            command.ServiceName, 
            command.Fingerprint,
            command.Severity,
            occurredAt,
            occurredAt.Add(slaDuration));

        _dbContext.Incidents.Add(newIncident);

        _dbContext.IncidentActivities.Add(
            IncidentActivity.Create(
                newIncident.Id,
                "Created",
                $"Incident created from incoming event. Severity: {command.Severity}.",
                "System",
                now));

        AddOutboxMessage(newIncident, now);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new IngestEventResult(
            newIncident.Id,
            true,
            newIncident.OccurrenceCount,
            "New incident created from incoming event.");
    }

    private void AddOutboxMessage(
        Incident incident,
        DateTimeOffset now)
    {
        var incidentEvent = new IncidentChangedEvent(
            incident.Id,
            incident.Title,
            incident.ServiceName,
            incident.Severity,
            incident.Status,
            incident.OccurrenceCount,
            incident.AssignedTo ?? string.Empty,
            incident.UpdatedAtUtc);

        var payload = JsonSerializer.Serialize(incidentEvent);

        var outboxMessage = OutboxMessage.Create(
            nameof(IncidentChangedEvent),
            payload,
            now);

        _dbContext.OutboxMessages.Add(outboxMessage);
    }

    private static TimeSpan GetSlaDuration(
        IncidentSeverity severity)
    {
        return severity switch
        {
            IncidentSeverity.Critical => TimeSpan.FromMinutes(30),
            IncidentSeverity.High => TimeSpan.FromHours(1),
            IncidentSeverity.Medium => TimeSpan.FromHours(4),
            IncidentSeverity.Low => TimeSpan.FromHours(8),
            _ => throw new ArgumentOutOfRangeException(nameof(severity))
        };
    }
}