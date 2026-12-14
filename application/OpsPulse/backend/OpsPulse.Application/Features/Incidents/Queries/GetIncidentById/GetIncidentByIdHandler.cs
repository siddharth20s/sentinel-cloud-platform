using Microsoft.EntityFrameworkCore;
using OpsPulse.Application.Abstractions.Persistence;
using OpsPulse.Application.Features.Incidents.Queries.Models;
using OpsPulse.Application.Features.Incidents.Queries.GetIncidentById;

namespace OpsPulse.Application.Features.Incidents.Queries.GetIncidentById;

public sealed class GetIncidentByIdHandler
{
    private readonly IApplicationDbContext _context;

    public GetIncidentByIdHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IncidentDto?> HandleAsync(
        GetIncidentByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        var incident = await _context.Incidents
            .AsNoTracking()
            .SingleOrDefaultAsync(
                x => x.Id == query.Id,
                cancellationToken);

        return incident is null
            ? null
            : IncidentMapper.ToDto(incident);
    }
}