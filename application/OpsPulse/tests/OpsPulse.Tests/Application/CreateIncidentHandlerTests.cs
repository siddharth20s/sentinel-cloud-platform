
using Microsoft.EntityFrameworkCore;
using Moq;
using OpsPulse.Application.Abstractions.Persistence;
using OpsPulse.Application.Features.Incidents.Commands.CreateIncident;
using OpsPulse.Application.Features.Incidents.Events;
using OpsPulse.Domain.Enums;
using OpsPulse.Tests.Infrastructure;

namespace OpsPulse.Tests.Application;

public class CreateIncidentHandlerTests
{
    [Fact]
    public async Task HandleAsync_ShouldCreateAndPersistIncident()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var dbContext = new TestDbContext(options);

        var contextMock = new Mock<IApplicationDbContext>();

        contextMock.Setup(x => x.Incidents)
            .Returns(dbContext.Incidents);

        contextMock.Setup(x => x.OutboxMessages)
            .Returns(dbContext.OutboxMessages);

        contextMock.Setup(x => x.SaveChangesAsync(
                It.IsAny<CancellationToken>()))
            .Returns<CancellationToken>(
                dbContext.SaveChangesAsync);

        var handler = new CreateIncidentHandler(contextMock.Object);

        var occurredAt = new DateTimeOffset(
            2026, 12, 8, 10, 0, 0, TimeSpan.Zero);

        var cancellationToken = CancellationToken.None;

        var command = new CreateIncidentCommand(
            "Payment API unavailable",
            "Health check returned HTTP 503",
            "Payment API",
            "payment-api-http-503",
            IncidentSeverity.High,
            occurredAt,
            occurredAt.AddHours(2));

        // Act
        var incidentId = await handler.HandleAsync(
            command, cancellationToken);

        // Assert
        var savedIncident = await dbContext.Incidents
            .FirstOrDefaultAsync(x => x.Id == incidentId);

        Assert.NotNull(savedIncident);
        Assert.NotEqual(Guid.Empty, incidentId);
        Assert.Equal(command.Title, savedIncident.Title);
        Assert.Equal(command.Description, savedIncident.Description);
        Assert.Equal(command.ServiceName, savedIncident.ServiceName);
        Assert.Equal(command.Fingerprint, savedIncident.Fingerprint);
        Assert.Equal(command.Severity, savedIncident.Severity);
        Assert.Equal(occurredAt, savedIncident.CreatedAtUtc);
        Assert.Equal(occurredAt.AddHours(2), savedIncident.SlaDueAtUtc);

        var outboxMessage = await dbContext.OutboxMessages
            .FirstOrDefaultAsync();

        Assert.NotNull(outboxMessage);
        Assert.Equal(
            nameof(IncidentChangedEvent),
            outboxMessage.Type);

        contextMock.Verify(
            x => x.SaveChangesAsync(cancellationToken),
            Times.Once);
    }
}
