using Microsoft.EntityFrameworkCore;
using OpsPulse.Application.Abstractions.Persistence;
using OpsPulse.Application.Features.Incidents.Queries.Models;

namespace OpsPulse.Application.Features.Incidents.Queries.GetIncidents;

public sealed class GetIncidentsHandler
{
    private readonly IApplicationDbContext _context;

    public GetIncidentsHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<IncidentDto>> HandleAsync(
        GetIncidentsQuery query,
        CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, query.Page);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        var incidents = _context.Incidents.AsNoTracking();

        if (query.Status.HasValue)
        {
            incidents = incidents.Where(
                x => x.Status == query.Status.Value);
        }

        if (query.Severity.HasValue)
        {
            incidents = incidents.Where(
                x => x.Severity == query.Severity.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.ServiceName))
        {
            var serviceName = query.ServiceName.Trim();

            incidents = incidents.Where(
                x => x.ServiceName == serviceName);
        }

        var totalCount = await incidents.CountAsync(
            cancellationToken);

        var results = await incidents
            .OrderByDescending(x => x.CreatedAtUtc)
            .ThenByDescending(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var items = results
            .Select(IncidentMapper.ToDto)
            .ToList();

        var totalPages = (int)Math.Ceiling(
            totalCount / (double)pageSize);

        return new PagedResult<IncidentDto>(
            items,
            page,
            pageSize,
            totalCount,
            totalPages
        );
    }
}