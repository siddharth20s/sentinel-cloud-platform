
using Microsoft.EntityFrameworkCore;
using Moq;
using OpsPulse.Application.Abstractions.Persistence;
using OpsPulse.Application.Features.Incidents.Commands.IngestEvent;
using OpsPulse.Domain.Entities;
using OpsPulse.Domain.Enums;
using OpsPulse.Tests.Infrastructure;
using Xunit;

namespace OpsPulse.Tests.Application.Features.Incidents.Commands.IngestEvent;

public class IngestEventHandlerTests
{
    private static readonly DateTimeOffset OccurredAt =
        new(2026, 12, 8, 10, 0, 0, TimeSpan.Zero);

    private static (TestDbContext Db, IngestEventHandler Handler)
        CreateHandler()
    {
        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var db = new TestDbContext(options);

        var mock = new Mock<IApplicationDbContext>();

        mock.SetupGet(x => x.Incidents).Returns(db.Incidents);
        mock.SetupGet(x => x.IncidentActivities).Returns(db.IncidentActivities);
        mock.SetupGet(x => x.OutboxMessages).Returns(db.OutboxMessages);

        mock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns((CancellationToken ct) => db.SaveChangesAsync(ct));

        return (db, new IngestEventHandler(mock.Object));
    }

    private static IngestEventCommand CreateCommand(
        IncidentSeverity severity = IncidentSeverity.High)
    {
        return new IngestEventCommand(
            "API response time exceeded threshold",
            "Response time exceeded 5 seconds.",
            "PaymentService",
            "payment-api-latency",
            severity,
            OccurredAt);
    }

    private static Incident CreateExistingIncident(
        IncidentSeverity severity = IncidentSeverity.Medium)
    {
        return Incident.Create(
            title: "Existing payment incident",
            description: "Existing incident description",
            serviceName: "PaymentService",
            fingerprint: "payment-api-latency",
            severity: severity,
            occurredAtUtc: OccurredAt,
            slaDueAtUtc: OccurredAt.AddHours(4));
    }

    [Fact]
    public async Task HandleAsync_NewEvent_CreatesIncidentAndRelatedRecords()
    {
        var (db, handler) = CreateHandler();
        await using var _ = db;

        var result = await handler.HandleAsync(CreateCommand(), CancellationToken.None);

        var incident = await db.Incidents.SingleAsync();

        Assert.True(result.IsNewIncident);
        Assert.Equal(incident.Id, result.IncidentId);
        Assert.Equal(1, result.OccurrenceCount);
        Assert.Equal("New incident created from incoming event.", result.Message);

        Assert.Equal("PaymentService", incident.ServiceName);
        Assert.Equal("payment-api-latency", incident.Fingerprint);
        Assert.Equal(IncidentSeverity.High, incident.Severity);
        Assert.Equal(OccurredAt.AddHours(1), incident.SlaDueAtUtc);

        Assert.Single(await db.IncidentActivities.ToListAsync());
        Assert.Single(await db.OutboxMessages.ToListAsync());
    }

    [Fact]
    public async Task HandleAsync_MatchingUnresolvedIncident_CorrelatesEvent()
    {
        var (db, handler) = CreateHandler();
        await using var _ = db;

        var existing = CreateExistingIncident();
        db.Incidents.Add(existing);
        await db.SaveChangesAsync();

        var result = await handler.HandleAsync(CreateCommand(), CancellationToken.None);

        var incidents = await db.Incidents.ToListAsync();

        Assert.False(result.IsNewIncident);
        Assert.Equal(existing.Id, result.IncidentId);
        Assert.Equal(2, result.OccurrenceCount);
        Assert.Single(incidents);
        Assert.Equal(
            "Event correlated with an existing incident.",
            result.Message);

        Assert.Single(await db.IncidentActivities.ToListAsync());
        Assert.Single(await db.OutboxMessages.ToListAsync());
    }

    [Fact]
    public async Task HandleAsync_HigherSeverityEvent_EscalatesExistingIncident()
    {
        var (db, handler) = CreateHandler();
        await using var _ = db;

        var existing = CreateExistingIncident(IncidentSeverity.Medium);
        db.Incidents.Add(existing);
        await db.SaveChangesAsync();

        await handler.HandleAsync(CreateCommand(IncidentSeverity.Critical), CancellationToken.None);

        Assert.Equal(IncidentSeverity.Critical, existing.Severity);
        Assert.Equal(2, existing.OccurrenceCount);
    }

    [Fact]
    public async Task HandleAsync_LowerSeverityEvent_DoesNotDowngradeIncident()
    {
        var (db, handler) = CreateHandler();
        await using var _ = db;

        var existing = CreateExistingIncident(IncidentSeverity.Critical);
        db.Incidents.Add(existing);
        await db.SaveChangesAsync();

        await handler.HandleAsync(CreateCommand(IncidentSeverity.Low), CancellationToken.None);

        Assert.Equal(IncidentSeverity.Critical, existing.Severity);
        Assert.Equal(2, existing.OccurrenceCount);
    }

    [Fact]
    public async Task HandleAsync_MatchingResolvedIncident_CreatesNewIncident()
    {
        var (db, handler) = CreateHandler();
        await using var _ = db;

        var existing = CreateExistingIncident();
        existing.Resolve(DateTimeOffset.UtcNow);

        db.Incidents.Add(existing);
        await db.SaveChangesAsync();

        var result = await handler.HandleAsync(CreateCommand(), CancellationToken.None);

        var incidents = await db.Incidents.ToListAsync();

        Assert.True(result.IsNewIncident);
        Assert.Equal(2, incidents.Count);
        Assert.NotEqual(existing.Id, result.IncidentId);
    }

    [Theory]
    [InlineData(IncidentSeverity.Critical, 30)]
    [InlineData(IncidentSeverity.High, 60)]
    [InlineData(IncidentSeverity.Medium, 240)]
    [InlineData(IncidentSeverity.Low, 480)]
    public async Task HandleAsync_NewIncident_SetsCorrectSlaDeadline(
        IncidentSeverity severity,
        int expectedMinutes)
    {
        var (db, handler) = CreateHandler();
        await using var _ = db;

        await handler.HandleAsync(CreateCommand(severity), CancellationToken.None);

        var incident = await db.Incidents.SingleAsync();

        Assert.Equal(
            OccurredAt.AddMinutes(expectedMinutes),
            incident.SlaDueAtUtc);
    }
}
