namespace OpsPulse.Application.Features.Incidents.Commands.IngestEvent;

public sealed record IngestEventResult(
    Guid IncidentId,
    bool IsNewIncident,
    int OccurrenceCount,
    string Message);