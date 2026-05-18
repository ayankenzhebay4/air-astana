using AirAstana.Flights.Application.Common.Interfaces;
using AirAstana.Flights.Application.Flights.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AirAstana.Flights.Application.Flights.Queries.GetFlights;

public class GetFlightsQueryHandler : IRequestHandler<GetFlightsQuery, IReadOnlyList<FlightDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly IFlightsCache _cache;

    public GetFlightsQueryHandler(IApplicationDbContext db, IFlightsCache cache)
    {
        _db = db;
        _cache = cache;
    }

    public async Task<IReadOnlyList<FlightDto>> Handle(GetFlightsQuery request, CancellationToken cancellationToken)
    {
        var flights = await _cache.GetAsync(cancellationToken);

        if (flights is null)
        {
            flights = await _db.Flights
                .AsNoTracking()
                .Select(f => FlightDto.FromEntity(f))
                .ToListAsync(cancellationToken);

            await _cache.SetAsync(flights, cancellationToken);
        }

        IEnumerable<FlightDto> filtered = flights;

        if (!string.IsNullOrWhiteSpace(request.Origin))
        {
            filtered = filtered.Where(f => string.Equals(f.Origin, request.Origin, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(request.Destination))
        {
            filtered = filtered.Where(f => string.Equals(f.Destination, request.Destination, StringComparison.OrdinalIgnoreCase));
        }

        return filtered.OrderBy(f => f.Arrival).ToList();
    }
}
