using System.Security.Claims;
using AirAstana.Flights.Application.Common.Interfaces;

namespace AirAstana.Flights.WebApi.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _accessor;

    public CurrentUserService(IHttpContextAccessor accessor)
    {
        _accessor = accessor;
    }

    public string? Username => _accessor.HttpContext?.User.FindFirstValue(ClaimTypes.Name);
    public string? Role => _accessor.HttpContext?.User.FindFirstValue(ClaimTypes.Role);
    public bool IsAuthenticated => _accessor.HttpContext?.User.Identity?.IsAuthenticated ?? false;
}
