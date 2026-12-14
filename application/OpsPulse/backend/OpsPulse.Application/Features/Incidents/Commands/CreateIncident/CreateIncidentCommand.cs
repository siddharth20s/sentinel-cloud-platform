using OpsPulse.Domain.Enums;

namespace OpsPulse.Application.Features.Incidents.Commands.CreateIncident;

public sealed record CreateIncidentCommand(
    string Title,
    string Description,
    string ServiceName,
    string Fingerprint,
    IncidentSeverity Severity,
    DateTimeOffset OccurredAtUtc,
    DateTimeOffset SlaDueAtUtc
);