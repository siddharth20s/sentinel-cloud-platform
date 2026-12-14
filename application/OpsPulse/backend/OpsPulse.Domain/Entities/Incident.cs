
using OpsPulse.Domain.Enums;
using OpsPulse.Domain.Exceptions;

namespace OpsPulse.Domain.Entities;

public sealed class Incident
{
    private Incident()
    {
    }

    public Guid Id { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public string ServiceName { get; private set; } = string.Empty;

    public string Fingerprint { get; private set; } = string.Empty;

    public IncidentSeverity Severity { get; private set; }

    public IncidentStatus Status { get; private set; }

    public string? AssignedTo { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }

    public DateTimeOffset UpdatedAtUtc { get; private set; }

    public DateTimeOffset? ResolvedAtUtc { get; private set; }

    public DateTimeOffset FirstOccurredAtUtc { get; private set; }

    public DateTimeOffset LastOccurredAtUtc { get; private set; }

    public DateTimeOffset SlaDueAtUtc { get; private set; }

    public int OccurrenceCount { get; private set; }

    public byte[] RowVersion { get; private set; } = [];

    public static Incident Create(
        string title,
        string description,
        string serviceName,
        string fingerprint,
        IncidentSeverity severity,
        DateTimeOffset occurredAtUtc,
        DateTimeOffset slaDueAtUtc)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Incident title is required.");

        if (string.IsNullOrWhiteSpace(serviceName))
            throw new DomainException("Service name is required.");

        if (string.IsNullOrWhiteSpace(fingerprint))
            throw new DomainException("Incident fingerprint is required.");

        if (slaDueAtUtc <= occurredAtUtc)
            throw new DomainException("SLA deadline must be after the occurrence time.");

        var occurredAt = occurredAtUtc.ToUniversalTime();

        return new Incident
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            Description = description?.Trim() ?? string.Empty,
            ServiceName = serviceName.Trim(),
            Fingerprint = fingerprint.Trim(),
            Severity = severity,
            Status = IncidentStatus.Open,
            CreatedAtUtc = occurredAt,
            UpdatedAtUtc = occurredAt,
            FirstOccurredAtUtc = occurredAt,
            LastOccurredAtUtc = occurredAt,
            SlaDueAtUtc = slaDueAtUtc.ToUniversalTime(),
            OccurrenceCount = 1
        };
    }

    public void Acknowledge(DateTimeOffset nowUtc)
    {
        EnsureStatus(IncidentStatus.Open);

        Status = IncidentStatus.Acknowledged;
        UpdatedAtUtc = nowUtc.ToUniversalTime();
    }

    public void StartInvestigation(DateTimeOffset nowUtc)
    {
        EnsureStatus(IncidentStatus.Acknowledged);

        Status = IncidentStatus.Investigating;
        UpdatedAtUtc = nowUtc.ToUniversalTime();
    }

    public void Resolve(DateTimeOffset nowUtc)
    {
        if (Status == IncidentStatus.Resolved)
            throw new DomainException("Incident is already resolved.");

        var resolvedAt = nowUtc.ToUniversalTime();

        Status = IncidentStatus.Resolved;
        ResolvedAtUtc = resolvedAt;
        UpdatedAtUtc = resolvedAt;
    }

    public void Reopen(DateTimeOffset nowUtc)
    {
        EnsureStatus(IncidentStatus.Resolved);

        Status = IncidentStatus.Open;
        ResolvedAtUtc = null;
        UpdatedAtUtc = nowUtc.ToUniversalTime();
    }

    public void AssignTo(string assignee, DateTimeOffset nowUtc)
    {
        if (string.IsNullOrWhiteSpace(assignee))
            throw new DomainException("Assignee is required.");

        AssignedTo = assignee.Trim();
        UpdatedAtUtc = nowUtc.ToUniversalTime();
    }


    public void RecordOccurrence(
        IncidentSeverity incomingSeverity,
        DateTimeOffset occurredAtUtc,
        DateTimeOffset nowUtc)
    {
        if (Status == IncidentStatus.Resolved)
            throw new DomainException(
                "Cannot correlate new events to a resolved incident.");

        OccurrenceCount++;

        var occurredAt = occurredAtUtc.ToUniversalTime();

        if (occurredAt > LastOccurredAtUtc)
            LastOccurredAtUtc = occurredAt;

        if (incomingSeverity > Severity)
            Severity = incomingSeverity;

        UpdatedAtUtc = nowUtc.ToUniversalTime();
    }


    private void EnsureStatus(IncidentStatus expectedStatus)
    {
        if (Status != expectedStatus)
        {
            throw new DomainException(
                $"Invalid incident transition. Expected {expectedStatus}, current status is {Status}.");
        }
    }
}
