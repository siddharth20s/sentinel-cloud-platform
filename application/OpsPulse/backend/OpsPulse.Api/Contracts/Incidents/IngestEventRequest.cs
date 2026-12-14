using System.ComponentModel.DataAnnotations;
using OpsPulse.Domain.Enums;

namespace OpsPulse.Api.Contracts.Incidents;

public sealed class IngestEventRequest
{
    [Required]
    [StringLength(200, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string ServiceName { get; set; } = string.Empty;

    [Required]
    [StringLength(300)]
    public string Fingerprint { get; set; } = string.Empty;

    [EnumDataType(typeof(IncidentSeverity))]
    public IncidentSeverity Severity { get; set; }

    public DateTimeOffset OccurredAtUtc { get; set; }
}