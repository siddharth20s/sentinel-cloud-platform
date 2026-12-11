namespace OpsPulse.Application.Features.Incidents.Queries.GetIncidentActivities;

public sealed record IncidentActivityDto(
    Guid Id,
    Guid IncidentId,
    string Action,
    string Details,
    string Actor,
    DateTimeOffset OccurredAtUtc);