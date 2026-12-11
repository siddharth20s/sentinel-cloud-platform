using Microsoft.AspNetCore.Mvc;
using OpsPulse.Api.Contracts.Incidents;
using OpsPulse.Application.Features.Incidents.Commands.CreateIncident;
using OpsPulse.Application.Features.Incidents.Queries.GetIncidentById;
using OpsPulse.Application.Features.Incidents.Queries.GetIncidents;
using OpsPulse.Application.Features.Incidents.Commands.AcknowledgeIncident;
using OpsPulse.Domain.Exceptions;
using OpsPulse.Application.Features.Incidents.Commands.StartInvestigation;
using OpsPulse.Application.Features.Incidents.Commands.ResolveIncident;
using OpsPulse.Application.Features.Incidents.Commands.ReopenIncident;
using OpsPulse.Application.Features.Incidents.Commands.AssignIncident;
using OpsPulse.Application.Features.Incidents.Queries.GetIncidentActivities;
using OpsPulse.Domain.Enums;
using OpsPulse.Application.Features.Incidents.Commands.IngestEvent;
using Microsoft.AspNetCore.Authorization;


namespace OpsPulse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class IncidentsController : ControllerBase
{
    private readonly CreateIncidentHandler _createIncidentHandler;
    private readonly GetIncidentByIdHandler _getIncidentByIdHandler;
    private readonly GetIncidentsHandler _getIncidentsHandler;
    private readonly AcknowledgeIncidentHandler _acknowledgeIncidentHandler;
    private readonly StartInvestigationHandler _startInvestigationHandler;
    private readonly ResolveIncidentHandler _resolveIncidentHandler;
    private readonly ReopenIncidentHandler _reopenIncidentHandler;
    private readonly AssignIncidentHandler _assignIncidentHandler;
    private readonly IngestEventHandler _ingestEventHandler;
    private readonly GetIncidentActivitiesHandler _getIncidentActivitiesHandler;

    public IncidentsController(
        CreateIncidentHandler createIncidentHandler,
        GetIncidentByIdHandler getIncidentByIdHandler,
        GetIncidentsHandler getIncidentsHandler,
        AcknowledgeIncidentHandler acknowledgeIncidentHandler,
        StartInvestigationHandler startInvestigationHandler,
        ResolveIncidentHandler resolveIncidentHandler,
        ReopenIncidentHandler reopenIncidentHandler,
        AssignIncidentHandler assignIncidentHandler,
        GetIncidentActivitiesHandler getIncidentActivitiesHandler,
        IngestEventHandler ingestEventHandler)
    {
        _createIncidentHandler = createIncidentHandler;
        _getIncidentByIdHandler = getIncidentByIdHandler;
        _getIncidentsHandler = getIncidentsHandler;
        _acknowledgeIncidentHandler = acknowledgeIncidentHandler;
        _startInvestigationHandler = startInvestigationHandler;
        _resolveIncidentHandler = resolveIncidentHandler;
        _reopenIncidentHandler = reopenIncidentHandler;
        _assignIncidentHandler = assignIncidentHandler;
        _getIncidentActivitiesHandler = getIncidentActivitiesHandler;
        _ingestEventHandler = ingestEventHandler;
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [Authorize(Roles = "Admin,Engineer")]
    public async Task<IActionResult> Create([FromBody] CreateIncidentRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateIncidentCommand(
            request.Title,
            request.Description,
            request.ServiceName,
            request.Fingerprint,
            request.Severity,
            request.OccurredAtUtc,
            request.SlaDueAtUtc
        );

        var incidentId = await _createIncidentHandler.HandleAsync(command, cancellationToken);

        return Created($"/api/incidents/{incidentId}",new { id = incidentId });
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] IncidentStatus? status = null,
        [FromQuery] IncidentSeverity? severity = null,
        [FromQuery] string? serviceName = null,
        CancellationToken cancellationToken = default)
    {
        var query = new GetIncidentsQuery(
            page,
            pageSize,
            status,
            severity,
            serviceName
        );

        var result = await _getIncidentsHandler.HandleAsync(
            query,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _getIncidentByIdHandler.HandleAsync(
            new GetIncidentByIdQuery(id),
            cancellationToken);

        if (result is null)
            return NotFound();

        return Ok(result);
    }

    [HttpPost("{id:guid}/acknowledge")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [Authorize(Roles = "Admin,Engineer")]
    public async Task<IActionResult> Acknowledge(
        Guid id,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _acknowledgeIncidentHandler.HandleAsync(
                new AcknowledgeIncidentCommand(id),
                cancellationToken);

            if (!result)
                return NotFound(new { message = "Incident not found." });

            return Ok(new { message = "Incident acknowledged successfully." });
        }
        catch (DomainException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }


    [HttpPost("{id:guid}/investigate")]
    [Authorize(Roles = "Admin,Engineer")]
    public async Task<IActionResult> Investigate(
        Guid id,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _startInvestigationHandler.HandleAsync(
                new StartInvestigationCommand(id),
                cancellationToken);

            if (!result)
                return NotFound(new { message = "Incident not found." });

            return Ok(new { message = "Investigation started." });
        }
        catch (DomainException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{id:guid}/resolve")]
    [Authorize(Roles = "Admin,Engineer")]
    public async Task<IActionResult> Resolve(
        Guid id,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _resolveIncidentHandler.HandleAsync(
                new ResolveIncidentCommand(id),
                cancellationToken);

            if (!result)
                return NotFound(new { message = "Incident not found." });

            return Ok(new { message = "Incident resolved." });
        }
        catch (DomainException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{id:guid}/reopen")]
    [Authorize(Roles = "Admin,Engineer")]
    public async Task<IActionResult> Reopen(
        Guid id,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _reopenIncidentHandler.HandleAsync(
                new ReopenIncidentCommand(id),
                cancellationToken);

            if (!result)
                return NotFound(new { message = "Incident not found." });

            return Ok(new { message = "Incident reopened." });
        }
        catch (DomainException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }


    [HttpPut("{id:guid}/assign")]
    [Authorize(Roles = "Admin,Engineer")]
    public async Task<IActionResult> Assign(
        Guid id,
        [FromBody] AssignIncidentRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _assignIncidentHandler.HandleAsync(
                new AssignIncidentCommand(id, request.Assignee),
                cancellationToken);

            if (!result)
                return NotFound(new { message = "Incident not found." });

            return Ok(new { message = $"Incident assigned to {request.Assignee}." });
        }
        catch (DomainException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id:guid}/activities")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetActivities(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _getIncidentActivitiesHandler.HandleAsync(
            new GetIncidentActivitiesQuery(id),
            cancellationToken);

        if (result is null)
            return NotFound(new { message = "Incident not found." });

        return Ok(result);
    }

    [HttpPost("events")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [Authorize(Roles = "Admin,Engineer")]
    public async Task<IActionResult> IngestEvent([FromBody] IngestEventRequest request, CancellationToken cancellationToken)
    {
        var command = new IngestEventCommand(
            request.Title,
            request.Description,
            request.ServiceName,
            request.Fingerprint,
            request.Severity,
            request.OccurredAtUtc);

        var result = await _ingestEventHandler.HandleAsync(command, cancellationToken);
        return Ok(result);
    }
}