using OpsPulse.Domain.Enums;

namespace OpsPulse.Application.Features.Incidents.Queries.Models;

public sealed record IncidentDto(
    Guid Id,
    string Title,
    string Description,
    string ServiceName,
    string Fingerprint,
    IncidentSeverity Severity,
    IncidentStatus Status,
    string? AssignedTo,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc,
    DateTimeOffset? ResolvedAtUtc,
    DateTimeOffset FirstOccurredAtUtc,
    DateTimeOffset LastOccurredAtUtc,
    DateTimeOffset SlaDueAtUtc,
    int OccurrenceCount,
    string RowVersion
);