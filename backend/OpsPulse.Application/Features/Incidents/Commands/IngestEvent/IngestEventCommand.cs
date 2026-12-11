using OpsPulse.Domain.Enums;

namespace OpsPulse.Application.Features.Incidents.Commands.IngestEvent;

public sealed record IngestEventCommand(
    string Title,
    string Description,
    string ServiceName,
    string Fingerprint,
    IncidentSeverity Severity,
    DateTimeOffset OccurredAtUtc);