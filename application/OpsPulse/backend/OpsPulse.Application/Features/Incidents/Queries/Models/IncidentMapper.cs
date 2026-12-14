using OpsPulse.Domain.Entities;

namespace OpsPulse.Application.Features.Incidents.Queries.Models;

public static class IncidentMapper
{
    public static IncidentDto ToDto(Incident incident)
    {
        return new IncidentDto(
            incident.Id,
            incident.Title,
            incident.Description,
            incident.ServiceName,
            incident.Fingerprint,
            incident.Severity,
            incident.Status,
            incident.AssignedTo,
            incident.CreatedAtUtc,
            incident.UpdatedAtUtc,
            incident.ResolvedAtUtc,
            incident.FirstOccurredAtUtc,
            incident.LastOccurredAtUtc,
            incident.SlaDueAtUtc,
            incident.OccurrenceCount,
            Convert.ToBase64String(incident.RowVersion)
        );
    }
}