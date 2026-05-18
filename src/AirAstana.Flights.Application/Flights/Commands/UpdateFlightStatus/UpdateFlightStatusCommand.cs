using AirAstana.Flights.Domain.Enums;
using MediatR;

namespace AirAstana.Flights.Application.Flights.Commands.UpdateFlightStatus;

public record UpdateFlightStatusCommand(int Id, FlightStatus Status) : IRequest<Unit>;
