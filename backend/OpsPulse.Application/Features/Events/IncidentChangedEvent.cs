using OpsPulse.Domain.Enums;

namespace OpsPulse.Application.Features.Incidents.Events;

public sealed record IncidentChangedEvent(
    Guid IncidentId,
    string Title,
    string ServiceName,
    IncidentSeverity Severity,
    IncidentStatus Status,
    int OccurrenceCount,
    string AssignedTo,
    DateTimeOffset UpdatedAtUtc);