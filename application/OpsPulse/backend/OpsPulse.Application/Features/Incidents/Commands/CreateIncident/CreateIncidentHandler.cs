
using System.Text.Json;
using OpsPulse.Application.Abstractions.Persistence;
using OpsPulse.Application.Features.Incidents.Events;
using OpsPulse.Domain.Entities;

namespace OpsPulse.Application.Features.Incidents.Commands.CreateIncident;

public sealed class CreateIncidentHandler
{
    private readonly IApplicationDbContext _context;

    public CreateIncidentHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> HandleAsync(
        CreateIncidentCommand command,
        CancellationToken cancellationToken = default)
    {
        var incident = Incident.Create(
            title: command.Title,
            description: command.Description,
            serviceName: command.ServiceName,
            fingerprint: command.Fingerprint,
            severity: command.Severity,
            occurredAtUtc: command.OccurredAtUtc,
            slaDueAtUtc: command.SlaDueAtUtc
        );

        _context.Incidents.Add(incident);

        var now = DateTimeOffset.UtcNow;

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

        _context.OutboxMessages.Add(outboxMessage);

        await _context.SaveChangesAsync(cancellationToken);

        return incident.Id;
    }
}
