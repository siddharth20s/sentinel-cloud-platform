
using OpsPulse.Domain.Entities;
using OpsPulse.Domain.Enums;
using OpsPulse.Domain.Exceptions;

namespace OpsPulse.Tests.Domain;

public class IncidentTests
{
    private static readonly DateTimeOffset Now =
        new(2026, 11, 24, 10, 0, 0, TimeSpan.Zero);

    private static Incident CreateIncident(
        IncidentSeverity severity = IncidentSeverity.Medium)
    {
        return Incident.Create(
            title: "Payment API unavailable",
            description: "Health check returned HTTP 503",
            serviceName: "Payment API",
            fingerprint: "payment-api-http-503",
            severity: severity,
            occurredAtUtc: Now,
            slaDueAtUtc: Now.AddHours(2));
    }

    
    [Fact]
    public void Create_ShouldInitializeIncidentCorrectly()
    {
        // Arrange & Act
        var incident = CreateIncident();

        // Assert
        Assert.NotEqual(Guid.Empty, incident.Id);
        Assert.Equal("Payment API unavailable", incident.Title);
        Assert.Equal("Health check returned HTTP 503", incident.Description);
        Assert.Equal("Payment API", incident.ServiceName);
        Assert.Equal("payment-api-http-503", incident.Fingerprint);

        Assert.Equal(IncidentSeverity.Medium, incident.Severity);
        Assert.Equal(IncidentStatus.Open, incident.Status);

        Assert.Equal(Now, incident.CreatedAtUtc);
        Assert.Equal(Now, incident.UpdatedAtUtc);
        Assert.Equal(Now, incident.FirstOccurredAtUtc);
        Assert.Equal(Now, incident.LastOccurredAtUtc);
        Assert.Equal(Now.AddHours(2), incident.SlaDueAtUtc);

        Assert.Equal(1, incident.OccurrenceCount);
        Assert.Null(incident.AssignedTo);
    }


    [Fact]
    public void Acknowledge_ShouldChangeStatusToAcknowledged()
    {
        var incident = CreateIncident();

        incident.Acknowledge(Now.AddMinutes(1));

        Assert.Equal(
            IncidentStatus.Acknowledged,
            incident.Status);
    }

    [Fact]
    public void Acknowledge_ShouldRejectInvalidTransition()
    {
        var incident = CreateIncident();

        incident.Acknowledge(Now.AddMinutes(1));

        Assert.Throws<DomainException>(
            () => incident.Acknowledge(Now.AddMinutes(2)));
    }

    [Fact]
    public void RecordOccurrence_ShouldIncrementOccurrenceCount()
    {
        var incident = CreateIncident();

        incident.RecordOccurrence(
            IncidentSeverity.Medium,
            Now.AddMinutes(5),
            Now.AddMinutes(5));

        Assert.Equal(2, incident.OccurrenceCount);
    }

    [Fact]
    public void RecordOccurrence_ShouldEscalateSeverity()
    {
        var incident = CreateIncident(IncidentSeverity.Low);

        incident.RecordOccurrence(
            IncidentSeverity.Critical,
            Now.AddMinutes(5),
            Now.AddMinutes(5));

        Assert.Equal(
            IncidentSeverity.Critical,
            incident.Severity);
    }

    [Fact]
    public void RecordOccurrence_ShouldNotDowngradeSeverity()
    {
        var incident = CreateIncident(IncidentSeverity.Critical);

        incident.RecordOccurrence(
            IncidentSeverity.Low,
            Now.AddMinutes(5),
            Now.AddMinutes(5));

        Assert.Equal(
            IncidentSeverity.Critical,
            incident.Severity);
    }

    [Fact]
    public void Resolve_ShouldRejectRepeatedResolution()
    {
        var incident = CreateIncident();

        incident.Resolve(Now.AddMinutes(5));

        Assert.Throws<DomainException>(
            () => incident.Resolve(Now.AddMinutes(10)));
    }


    [Theory]
    [InlineData("", "Payment API", "payment-api-http-503")]
    [InlineData("   ", "Payment API", "payment-api-http-503")]
    [InlineData("Payment API unavailable", "", "payment-api-http-503")]
    [InlineData("Payment API unavailable", "   ", "payment-api-http-503")]
    [InlineData("Payment API unavailable", "Payment API", "")]
    [InlineData("Payment API unavailable", "Payment API", "   ")]
    public void Create_ShouldRejectInvalidRequiredFields(
        string title,
        string serviceName,
        string fingerprint)
    {
        Assert.Throws<DomainException>(() =>
            Incident.Create(
                title,
                "Health check returned HTTP 503",
                serviceName,
                fingerprint,
                IncidentSeverity.Medium,
                Now,
                Now.AddHours(2)));
    }

    [Fact]
    public void Create_ShouldRejectInvalidSlaDeadline()
    {
        Assert.Throws<DomainException>(() =>
            Incident.Create(
                "Payment API unavailable",
                "Health check returned HTTP 503",
                "Payment API",
                "payment-api-http-503",
                IncidentSeverity.Medium,
                Now,
                Now));
    }


    [Fact]
    public void StartInvestigation_ShouldChangeStatusToInvestigating()
    {
        var incident = CreateIncident();
        incident.Acknowledge(Now.AddMinutes(1));

        incident.StartInvestigation(Now.AddMinutes(2));

        Assert.Equal(IncidentStatus.Investigating, incident.Status);
    }

    [Fact]
    public void Reopen_ShouldChangeStatusToOpen()
    {
        var incident = CreateIncident();
        incident.Resolve(Now.AddMinutes(1));

        incident.Reopen(Now.AddMinutes(2));

        Assert.Equal(IncidentStatus.Open, incident.Status);
    }

    [Fact]
    public void AssignTo_ShouldStoreTrimmedAssignee()
    {
        var incident = CreateIncident();

        incident.AssignTo("  Siddharth  ", Now.AddMinutes(1));

        Assert.Equal("Siddharth", incident.AssignedTo);
    }

    [Fact]
    public void AssignTo_ShouldRejectEmptyAssignee()
    {
        var incident = CreateIncident();

        Assert.Throws<DomainException>(
            () => incident.AssignTo("  ", Now.AddMinutes(1)));
    }

    [Fact]
    public void RecordOccurrence_ShouldRejectResolvedIncident()
    {
        var incident = CreateIncident();
        incident.Resolve(Now.AddMinutes(1));

        Assert.Throws<DomainException>(() =>
            incident.RecordOccurrence(
                IncidentSeverity.Critical,
                Now.AddMinutes(2),
                Now.AddMinutes(2)));
    }


    [Fact]
    public void StartInvestigation_ShouldRejectInvalidTransition()
    {
        var incident = CreateIncident();

        Assert.Throws<DomainException>(
            () => incident.StartInvestigation(Now.AddMinutes(1)));
    }

    [Fact]
    public void Reopen_ShouldRejectUnresolvedIncident()
    {
        var incident = CreateIncident();

        Assert.Throws<DomainException>(
            () => incident.Reopen(Now.AddMinutes(1)));
    }

    [Fact]
    public void RecordOccurrence_ShouldUpdateLastOccurredAtOnlyWhenLater()
    {
        var incident = CreateIncident();

        // Older occurrence should not change LastOccurredAtUtc
        incident.RecordOccurrence(
            IncidentSeverity.Medium,
            Now.AddMinutes(-5),
            Now.AddMinutes(1));

        Assert.Equal(Now, incident.LastOccurredAtUtc);

        // Newer occurrence should update it
        incident.RecordOccurrence(
            IncidentSeverity.Medium,
            Now.AddMinutes(10),
            Now.AddMinutes(10));

        Assert.Equal(Now.AddMinutes(10), incident.LastOccurredAtUtc);
    }


}
