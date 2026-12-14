using System.ComponentModel.DataAnnotations;
using OpsPulse.Domain.Enums;

namespace OpsPulse.Api.Contracts.Incidents;

public sealed class CreateIncidentRequest
{
    [Required]
    [StringLength(200, MinimumLength = 3)]
    public string Title { get; init; } = string.Empty;

    [StringLength(2000)]
    public string Description { get; init; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string ServiceName { get; init; } = string.Empty;

    [Required]
    [StringLength(300)]
    public string Fingerprint { get; init; } = string.Empty;

    [EnumDataType(typeof(IncidentSeverity))]
    public IncidentSeverity Severity { get; init; }

    public DateTimeOffset OccurredAtUtc { get; init; }

    public DateTimeOffset SlaDueAtUtc { get; init; }
}