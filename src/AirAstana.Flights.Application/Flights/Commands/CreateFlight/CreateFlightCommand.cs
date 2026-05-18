using AirAstana.Flights.Domain.Enums;
using MediatR;

namespace AirAstana.Flights.Application.Flights.Commands.CreateFlight;

public record CreateFlightCommand(
    string Origin,
    string Destination,
    DateTimeOffset Departure,
    DateTimeOffset Arrival,
    FlightStatus Status) : IRequest<int>;
