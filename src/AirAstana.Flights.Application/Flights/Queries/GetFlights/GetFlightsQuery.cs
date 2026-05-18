using AirAstana.Flights.Application.Flights.Dtos;
using MediatR;

namespace AirAstana.Flights.Application.Flights.Queries.GetFlights;

public record GetFlightsQuery(string? Origin, string? Destination) : IRequest<IReadOnlyList<FlightDto>>;
