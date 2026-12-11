
using OpsPulse.Application.Features.Incidents.Events;

namespace OpsPulse.Application.Abstractions.Notifications;

public interface IIncidentNotifier
{
    Task NotifyIncidentChangedAsync(
        IncidentChangedEvent incidentEvent,
        CancellationToken cancellationToken);
}
