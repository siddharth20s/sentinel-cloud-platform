using OpsPulse.Domain.Enums;

namespace OpsPulse.Application.Features.Incidents.Queries.GetIncidents;

public sealed record GetIncidentsQuery(
    int Page = 1,
    int PageSize = 10,
    IncidentStatus? Status = null,
    IncidentSeverity? Severity = null,
    string? ServiceName = null
);