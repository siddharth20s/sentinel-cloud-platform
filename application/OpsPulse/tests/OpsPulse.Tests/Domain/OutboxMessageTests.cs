
using OpsPulse.Domain.Entities;

namespace OpsPulse.Tests.Domain;

public class OutboxMessageTests
{
    private static readonly DateTimeOffset Now =
        new(2026, 12, 8, 10, 0, 0, TimeSpan.Zero);

    private static OutboxMessage CreateMessage()
    {
        return OutboxMessage.Create(
            "IncidentChangedEvent",
            """{"incidentId":"test"}""",
            Now);
    }

    [Fact]
    public void Create_ShouldInitializeMessageCorrectly()
    {
        var message = CreateMessage();

        Assert.NotEqual(Guid.Empty, message.Id);
        Assert.Equal("IncidentChangedEvent", message.Type);
        Assert.Equal("""{"incidentId":"test"}""", message.Payload);
        Assert.Equal(Now, message.OccurredAtUtc);

        Assert.Null(message.ProcessedAtUtc);
        Assert.Null(message.Error);
        Assert.Equal(0, message.AttemptCount);
        Assert.Null(message.NextAttemptAtUtc);
        Assert.Null(message.DeadLetteredAtUtc);
    }

    [Fact] 
    public void MarkFailed_ShouldIncrementAttemptCount()
    {
        var message = CreateMessage();

        message.MarkFailed(
            "Notification failed",
            Now.AddSeconds(1),
            Now.AddSeconds(4));

        Assert.Equal(1, message.AttemptCount);
        Assert.Equal("Notification failed", message.Error);
    }

    [Fact]
    public void MarkFailed_ShouldScheduleNextRetry()
    {
        var message = CreateMessage();
        var failedAt = Now.AddSeconds(1);
        var nextAttempt = failedAt.AddSeconds(3);

        message.MarkFailed(
            "Connection unavailable",
            failedAt,
            nextAttempt);

        Assert.Equal(nextAttempt, message.NextAttemptAtUtc);
        Assert.Null(message.DeadLetteredAtUtc);
    }

    [Fact]
    public void MarkProcessed_ShouldClearErrorAndRetrySchedule()
    {
        var message = CreateMessage();

        message.MarkFailed(
            "Temporary failure",
            Now.AddSeconds(1),
            Now.AddSeconds(4));

        var processedAt = Now.AddSeconds(5);

        message.MarkProcessed(processedAt);

        Assert.Equal(processedAt, message.ProcessedAtUtc);
        Assert.Null(message.Error);
        Assert.Null(message.NextAttemptAtUtc);
        Assert.Equal(1, message.AttemptCount);
    }

    [Fact]
    public void MarkFailed_ShouldDeadLetterAfterFiveAttempts()
    {
        var message = CreateMessage();

        for (var attempt = 1; attempt <= 5; attempt++)
        {
            var failedAt = Now.AddSeconds(attempt);

            message.MarkFailed(
                $"Failure {attempt}",
                failedAt,
                failedAt.AddSeconds(3));
        }

        Assert.Equal(5, message.AttemptCount);
        Assert.NotNull(message.DeadLetteredAtUtc);
        Assert.Null(message.NextAttemptAtUtc);
        Assert.Equal("Failure 5", message.Error);
    }

    [Fact]
    public void MarkFailed_ShouldNotDeadLetterBeforeFiveAttempts()
    {
        var message = CreateMessage();

        for (var attempt = 1; attempt <= 4; attempt++)
        {
            var failedAt = Now.AddSeconds(attempt);

            message.MarkFailed(
                $"Failure {attempt}",
                failedAt,
                failedAt.AddSeconds(3));
        }

        Assert.Equal(4, message.AttemptCount);
        Assert.Null(message.DeadLetteredAtUtc);
        Assert.NotNull(message.NextAttemptAtUtc);
    }
}
