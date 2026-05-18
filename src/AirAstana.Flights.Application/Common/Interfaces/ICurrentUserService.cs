namespace AirAstana.Flights.Application.Common.Interfaces;

public interface ICurrentUserService
{
    string? Username { get; }
    string? Role { get; }
    bool IsAuthenticated { get; }
}
