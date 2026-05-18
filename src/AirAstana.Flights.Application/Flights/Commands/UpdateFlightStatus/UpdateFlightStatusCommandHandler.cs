using AirAstana.Flights.Application.Common.Exceptions;
using AirAstana.Flights.Application.Common.Interfaces;
using AirAstana.Flights.Domain.Entities;
using MediatR;

namespace AirAstana.Flights.Application.Flights.Commands.UpdateFlightStatus;

public class UpdateFlightStatusCommandHandler : IRequestHandler<UpdateFlightStatusCommand, Unit>
{
    private readonly IApplicationDbContext _db;
    private readonly IFlightsCache _cache;

    public UpdateFlightStatusCommandHandler(IApplicationDbContext db, IFlightsCache cache)
    {
        _db = db;
        _cache = cache;
    }

    public async Task<Unit> Handle(UpdateFlightStatusCommand request, CancellationToken cancellationToken)
    {
        var flight = await _db.Flights.FindAsync(new object?[] { request.Id }, cancellationToken);
        if (flight is null)
        {
            throw new NotFoundException(nameof(Flight), request.Id);
        }

        flight.Status = request.Status;
        await _db.SaveChangesAsync(cancellationToken);
        await _cache.InvalidateAsync(cancellationToken);

        return Unit.Value;
    }
}
