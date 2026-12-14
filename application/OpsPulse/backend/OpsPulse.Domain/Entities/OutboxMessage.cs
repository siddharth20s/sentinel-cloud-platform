
namespace OpsPulse.Domain.Entities;

public sealed class OutboxMessage
{
    private const int MaxAttempts = 5;

    public Guid Id { get; private set; }

    public string Type { get; private set; } = string.Empty;

    public string Payload { get; private set; } = string.Empty;

    public DateTimeOffset OccurredAtUtc { get; private set; }

    public DateTimeOffset? ProcessedAtUtc { get; private set; }

    public string? Error { get; private set; }

    public int AttemptCount { get; private set; }

    public DateTimeOffset? NextAttemptAtUtc { get; private set; }

    public DateTimeOffset? DeadLetteredAtUtc { get; private set; }

    private OutboxMessage()
    {
    }

    public static OutboxMessage Create(
        string type,
        string payload,
        DateTimeOffset occurredAtUtc)
    {
        return new OutboxMessage
        {
            Id = Guid.NewGuid(),
            Type = type,
            Payload = payload,
            OccurredAtUtc = occurredAtUtc,
            ProcessedAtUtc = null,
            Error = null,
            AttemptCount = 0,
            NextAttemptAtUtc = null,
            DeadLetteredAtUtc = null
        };
    }

    public void MarkProcessed(DateTimeOffset processedAtUtc)
    {
        ProcessedAtUtc = processedAtUtc;
        Error = null;
        NextAttemptAtUtc = null;
    }

    public void MarkFailed(
        string error,
        DateTimeOffset failedAtUtc,
        DateTimeOffset nextAttemptAtUtc)
    {
        AttemptCount++;
        Error = error;

        if (AttemptCount >= MaxAttempts)
        {
            DeadLetteredAtUtc = failedAtUtc;
            NextAttemptAtUtc = null;
            return;
        }

        NextAttemptAtUtc = nextAttemptAtUtc;
    }
}
