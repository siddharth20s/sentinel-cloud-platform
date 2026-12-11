namespace OpsPulse.Domain.Entities;

public sealed class IncidentActivity
{
    private IncidentActivity()
    {
    }

    public Guid Id { get; private set; }

    public Guid IncidentId { get; private set; }

    public string Action { get; private set; } = string.Empty;

    public string Details { get; private set; } = string.Empty;

    public string Actor { get; private set; } = string.Empty;

    public DateTimeOffset OccurredAtUtc { get; private set; }

    public static IncidentActivity Create(
        Guid incidentId,
        string action,
        string details,
        string actor,
        DateTimeOffset occurredAtUtc)
    {
        return new IncidentActivity
        {
            Id = Guid.NewGuid(),
            IncidentId = incidentId,
            Action = action,
            Details = details,
            Actor = actor,
            OccurredAtUtc = occurredAtUtc.ToUniversalTime()
        };
    }
}