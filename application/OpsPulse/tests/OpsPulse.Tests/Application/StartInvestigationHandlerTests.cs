
using Microsoft.EntityFrameworkCore;
using Moq;
using OpsPulse.Application.Abstractions.Persistence;
using OpsPulse.Application.Features.Incidents.Commands.StartInvestigation;
using OpsPulse.Domain.Entities;
using OpsPulse.Domain.Enums;
using OpsPulse.Domain.Exceptions;
using OpsPulse.Tests.Infrastructure;

namespace OpsPulse.Tests.Application;

public class StartInvestigationHandlerTests
{
    [Fact]
    public async Task HandleAsync_ShouldStartInvestigationAndCreateActivity()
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

        incident.Acknowledge(occurredAt.AddMinutes(5));

        dbContext.Incidents.Add(incident);
        await dbContext.SaveChangesAsync();

        var contextMock = new Mock<IApplicationDbContext>();

        contextMock.Setup(x => x.Incidents)
            .Returns(dbContext.Incidents);

        contextMock.Setup(x => x.IncidentActivities)
            .Returns(dbContext.IncidentActivities);

        contextMock.Setup(x => x.SaveChangesAsync(
                It.IsAny<CancellationToken>()))
            .Returns<CancellationToken>(
                dbContext.SaveChangesAsync);

        var handler = new StartInvestigationHandler(contextMock.Object);
        var cancellationToken = new CancellationToken();

        var command = new StartInvestigationCommand(incident.Id);

        // Act
        var result = await handler.HandleAsync(command, cancellationToken);

        // Assert
        Assert.True(result);

        var updatedIncident = await dbContext.Incidents
            .FirstAsync(x => x.Id == incident.Id);

        Assert.Equal(
            IncidentStatus.Investigating,
            updatedIncident.Status);

        var activity = await dbContext.IncidentActivities
            .FirstOrDefaultAsync(x => x.IncidentId == incident.Id);

        Assert.NotNull(activity);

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

        var handler = new StartInvestigationHandler(contextMock.Object);

        var command = new StartInvestigationCommand(Guid.NewGuid());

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
    public async Task HandleAsync_ShouldThrowWhenIncidentIsNotAcknowledged()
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

        var handler = new StartInvestigationHandler(contextMock.Object);

        var command = new StartInvestigationCommand(incident.Id);

        // Act & Assert
        await Assert.ThrowsAsync<DomainException>(
            () => handler.HandleAsync(command, CancellationToken.None));

        contextMock.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
