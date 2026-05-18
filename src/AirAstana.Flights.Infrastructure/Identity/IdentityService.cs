using AirAstana.Flights.Application.Common.Interfaces;
using AirAstana.Flights.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AirAstana.Flights.Infrastructure.Identity;

public class IdentityService : IIdentityService
{
    private readonly ApplicationDbContext _db;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtTokenGenerator _jwt;

    public IdentityService(ApplicationDbContext db, IPasswordHasher hasher, IJwtTokenGenerator jwt)
    {
        _db = db;
        _hasher = hasher;
        _jwt = jwt;
    }

    public async Task<AuthenticationResult> AuthenticateAsync(string username, string password, CancellationToken cancellationToken)
    {
        var user = await _db.Users
            .Include(u => u.Role)
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Username == username, cancellationToken);

        if (user is null || user.Role is null)
        {
            return new AuthenticationResult(false, null, null, "Invalid username or password.");
        }

        if (!_hasher.Verify(password, user.PasswordHash))
        {
            return new AuthenticationResult(false, null, null, "Invalid username or password.");
        }

        var token = _jwt.Generate(user.Username, user.Role.Code);
        return new AuthenticationResult(true, token, user.Role.Code, null);
    }
}
