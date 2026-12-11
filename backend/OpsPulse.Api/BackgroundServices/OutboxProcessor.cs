using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using OpsPulse.Application.Abstractions.Persistence;
using OpsPulse.Application.Features.Incidents.Events;
using OpsPulse.Application.Abstractions.Notifications;

namespace OpsPulse.Api.BackgroundServices;

public sealed class OutboxProcessor : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    //private readonly IHubContext<IncidentHub> _hubContext;
    private readonly IIncidentNotifier _incidentNotifier;
    private readonly ILogger<OutboxProcessor> _logger;

    public OutboxProcessor(
        IServiceScopeFactory scopeFactory,
        IIncidentNotifier incidentNotifier,
        //IHubContext<IncidentHub> hubContext,
        ILogger<OutboxProcessor> logger)
    {
        _scopeFactory = scopeFactory;
        _incidentNotifier = incidentNotifier;
       // _hubContext = hubContext;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        _logger.LogInformation("Outbox processor started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessPendingMessagesAsync(stoppingToken);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error while processing Outbox messages.");
            }

            try
            {
                await Task.Delay(
                    TimeSpan.FromSeconds(3),
                    stoppingToken);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }

        _logger.LogInformation("Outbox processor stopped.");
    }

    private async Task ProcessPendingMessagesAsync(
        CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<IApplicationDbContext>();

        var now = DateTimeOffset.UtcNow;

        var pendingMessages = await dbContext.OutboxMessages
            .Where(x =>
                x.ProcessedAtUtc == null &&
                x.DeadLetteredAtUtc == null &&
                (x.NextAttemptAtUtc == null ||
                x.NextAttemptAtUtc <= now))
            .OrderBy(x => x.OccurredAtUtc)
            .Take(20)
            .ToListAsync(cancellationToken);

        foreach (var message in pendingMessages)
        {
            try
            {
                if (message.Type != nameof(IncidentChangedEvent))
                {
                    throw new InvalidOperationException(
                        $"Unsupported Outbox message type: {message.Type}");
                }

                var incidentEvent =
                    JsonSerializer.Deserialize<IncidentChangedEvent>(
                        message.Payload);

                if (incidentEvent is null)
                {
                    throw new InvalidOperationException(
                        "Outbox payload could not be deserialized.");
                }

                // await _hubContext.Clients.All.SendAsync(
                //     "IncidentChanged",
                //     incidentEvent,
                //     cancellationToken);

                await _incidentNotifier.NotifyIncidentChangedAsync(
                        incidentEvent,
                        cancellationToken);

                message.MarkProcessed(DateTimeOffset.UtcNow);

                _logger.LogInformation(
                    "Processed Outbox message {MessageId} for incident {IncidentId}",
                    message.Id,
                    incidentEvent.IncidentId);
            }
            catch (Exception ex)
                when (ex is not OperationCanceledException)
            {
                var failedAtUtc = DateTimeOffset.UtcNow;

                var delaySeconds = Math.Pow(2, message.AttemptCount) * 3;

                var nextAttemptAtUtc = failedAtUtc.AddSeconds(delaySeconds);

                message.MarkFailed(
                    ex.Message,
                    failedAtUtc,
                    nextAttemptAtUtc);

                if (message.DeadLetteredAtUtc.HasValue)
                {
                    _logger.LogCritical(
                        ex,
                        "Outbox message {MessageId} exhausted all retry attempts and was dead-lettered.",
                        message.Id);
                }
                else
                {
                    _logger.LogWarning(
                        ex,
                        "Outbox message {MessageId} failed. Attempt {AttemptCount}. Next retry at {NextAttemptAtUtc}.",
                        message.Id,
                        message.AttemptCount,
                        message.NextAttemptAtUtc);
                }
            }
        }

        if (pendingMessages.Count > 0)
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}