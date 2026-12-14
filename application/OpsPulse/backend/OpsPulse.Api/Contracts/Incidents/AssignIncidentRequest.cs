using System.ComponentModel.DataAnnotations;

namespace OpsPulse.Api.Contracts.Incidents;

public sealed class AssignIncidentRequest
{
    [Required]
    [StringLength(200, MinimumLength = 2)]
    public string Assignee { get; set; } = string.Empty;
}