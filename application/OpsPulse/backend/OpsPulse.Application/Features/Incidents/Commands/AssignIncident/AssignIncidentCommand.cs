namespace OpsPulse.Application.Features.Incidents.Commands.AssignIncident;

public sealed record AssignIncidentCommand(Guid IncidentId, string Assignee);