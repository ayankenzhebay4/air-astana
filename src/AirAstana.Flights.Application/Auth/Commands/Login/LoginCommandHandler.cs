using AirAstana.Flights.Application.Common.Exceptions;
using AirAstana.Flights.Application.Common.Interfaces;
using MediatR;

namespace AirAstana.Flights.Application.Auth.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResponse>
{
    private readonly IIdentityService _identity;

    public LoginCommandHandler(IIdentityService identity)
    {
        _identity = identity;
    }

    public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var result = await _identity.AuthenticateAsync(request.Username, request.Password, cancellationToken);

        if (!result.Succeeded || result.Token is null || result.Role is null)
        {
            throw new AuthenticationException(result.Error ?? "Invalid username or password.");
        }

        return new LoginResponse(result.Token, result.Role);
    }
}
