using MediatR;

namespace AirAstana.Flights.Application.Auth.Commands.Login;

public record LoginCommand(string Username, string Password) : IRequest<LoginResponse>;

public record LoginResponse(string Token, string Role);
