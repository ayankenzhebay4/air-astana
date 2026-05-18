using AirAstana.Flights.Application.Common.Interfaces;
using AirAstana.Flights.Domain.Entities;
using MediatR;

namespace AirAstana.Flights.Application.Flights.Commands.CreateFlight;

public class CreateFlightCommandHandler : IRequestHandler<CreateFlightCommand, int>
{
    private readonly IApplicationDbContext _db;
    private readonly IFlightsCache _cache;

    public CreateFlightCommandHandler(IApplicationDbContext db, IFlightsCache cache)
    {
        _db = db;
        _cache = cache;
    }

    public async Task<int> Handle(CreateFlightCommand request, CancellationToken cancellationToken)
    {
        var flight = new Flight
        {
            Origin = request.Origin,
            Destination = request.Destination,
            Departure = request.Departure,
            Arrival = request.Arrival,
            Status = request.Status
        };

        _db.Flights.Add(flight);
        await _db.SaveChangesAsync(cancellationToken);
        await _cache.InvalidateAsync(cancellationToken);

        return flight.Id;
    }
}
