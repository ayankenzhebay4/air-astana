using AirAstana.Flights.Application.Flights.Dtos;

namespace AirAstana.Flights.Application.Common.Interfaces;

public interface IFlightsCache
{
    Task<IReadOnlyList<FlightDto>?> GetAsync(CancellationToken cancellationToken);
    Task SetAsync(IReadOnlyList<FlightDto> flights, CancellationToken cancellationToken);
    Task InvalidateAsync(CancellationToken cancellationToken);
}
