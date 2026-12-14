
using Microsoft.EntityFrameworkCore;
using Moq;
using OpsPulse.Application.Abstractions.Persistence;
using OpsPulse.Application.Features.Incidents.Commands.ReopenIncident;
using OpsPulse.Application.Features.Incidents.Events;
using OpsPulse.Domain.Entities;
using OpsPulse.Domain.Enums;
using OpsPulse.Domain.Exceptions;
using OpsPulse.Tests.Infrastructure;

namespace OpsPulse.Tests.Application;

public class ReopenIncidentHandlerTests
{
    [Fact]
    public async Task HandleAsync_ShouldReopenIncidentAndCreateActivity()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var dbContext = new TestDbContext(options);

        var occurredAt = DateTimeOffset.UtcNow;

        var incident = Incident.Create(
            "Payment API unavailable",
            "Health check returned HTTP 503",
            "Payment API",
            "payment-api-http-503",
            IncidentSeverity.High,
            occurredAt,
            occurredAt.AddHours(2));

        incident.Resolve(occurredAt.AddMinutes(10));

        dbContext.Incidents.Add(incident);
        await dbContext.SaveChangesAsync();

        var contextMock = new Mock<IApplicationDbContext>();

        contextMock.Setup(x => x.Incidents)
            .Returns(dbContext.Incidents);

        contextMock.Setup(x => x.IncidentActivities)
            .Returns(dbContext.IncidentActivities);

        contextMock.Setup(x => x.OutboxMessages)
            .Returns(dbContext.OutboxMessages);

        contextMock.Setup(x => x.SaveChangesAsync(
                It.IsAny<CancellationToken>()))
            .Returns<CancellationToken>(
                dbContext.SaveChangesAsync);

        var handler = new ReopenIncidentHandler(contextMock.Object);
        var cancellationToken = CancellationToken.None;

        var command = new ReopenIncidentCommand(incident.Id);

        // Act
        var result = await handler.HandleAsync(command, cancellationToken);

        // Assert
        Assert.True(result);

        var updatedIncident = await dbContext.Incidents
            .FirstAsync(x => x.Id == incident.Id);

        Assert.Equal(IncidentStatus.Open, updatedIncident.Status);
        Assert.Null(updatedIncident.ResolvedAtUtc);

        var activity = await dbContext.IncidentActivities
            .FirstOrDefaultAsync(x => x.IncidentId == incident.Id);

        Assert.NotNull(activity);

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

    [Fact]
    public async Task HandleAsync_ShouldReturnFalseWhenIncidentDoesNotExist()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var dbContext = new TestDbContext(options);

        var contextMock = new Mock<IApplicationDbContext>();

        contextMock.Setup(x => x.Incidents)
            .Returns(dbContext.Incidents);

        var handler = new ReopenIncidentHandler(contextMock.Object);

        var command = new ReopenIncidentCommand(Guid.NewGuid());

        // Act
        var result = await handler.HandleAsync(
            command, CancellationToken.None);

        // Assert
        Assert.False(result);

        contextMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task HandleAsync_ShouldThrowWhenIncidentIsNotResolved()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var dbContext = new TestDbContext(options);

        var occurredAt = DateTimeOffset.UtcNow;

        var incident = Incident.Create(
            "Payment API unavailable",
            "Health check returned HTTP 503",
            "Payment API",
            "payment-api-http-503",
            IncidentSeverity.High,
            occurredAt,
            occurredAt.AddHours(2));

        dbContext.Incidents.Add(incident);
        await dbContext.SaveChangesAsync();

        var contextMock = new Mock<IApplicationDbContext>();

        contextMock.Setup(x => x.Incidents)
            .Returns(dbContext.Incidents);

        contextMock.Setup(x => x.IncidentActivities)
            .Returns(dbContext.IncidentActivities);

        var handler = new ReopenIncidentHandler(contextMock.Object);

        var command = new ReopenIncidentCommand(incident.Id);

        // Act & Assert
        await Assert.ThrowsAsync<DomainException>(
            () => handler.HandleAsync(command, CancellationToken.None));

        contextMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);

        Assert.Empty(await dbContext.OutboxMessages.ToListAsync());
    }
}
