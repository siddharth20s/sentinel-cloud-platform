
using Microsoft.AspNetCore.SignalR;
using OpsPulse.Api.Hubs;
using OpsPulse.Application.Abstractions.Notifications;
using OpsPulse.Application.Features.Incidents.Events;

namespace OpsPulse.Api.Notifications;

public sealed class SignalRIncidentNotifier : IIncidentNotifier
{
    private readonly IHubContext<IncidentHub> _hubContext;

    public SignalRIncidentNotifier(
        IHubContext<IncidentHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public Task NotifyIncidentChangedAsync(
        IncidentChangedEvent incidentEvent,
        CancellationToken cancellationToken)
    {
        return _hubContext.Clients.All.SendAsync(
            "IncidentChanged",
            incidentEvent,
            cancellationToken);
    }
}
