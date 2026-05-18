namespace AirAstana.Flights.Application.Common.Interfaces;

public interface IIdentityService
{
    Task<AuthenticationResult> AuthenticateAsync(string username, string password, CancellationToken cancellationToken);
}

public record AuthenticationResult(bool Succeeded, string? Token, string? Role, string? Error);
