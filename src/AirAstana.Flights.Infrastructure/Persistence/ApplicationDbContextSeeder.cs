using AirAstana.Flights.Domain.Entities;
using AirAstana.Flights.Domain.Enums;
using AirAstana.Flights.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AirAstana.Flights.Infrastructure.Persistence;

public class ApplicationDbContextSeeder
{
    private readonly ApplicationDbContext _db;
    private readonly IPasswordHasher _hasher;
    private readonly ILogger<ApplicationDbContextSeeder> _logger;

    public ApplicationDbContextSeeder(
        ApplicationDbContext db,
        IPasswordHasher hasher,
        ILogger<ApplicationDbContextSeeder> logger)
    {
        _db = db;
        _hasher = hasher;
        _logger = logger;
    }

    public async Task MigrateAsync(CancellationToken cancellationToken = default)
    {
        if (_db.Database.IsRelational())
        {
            await _db.Database.MigrateAsync(cancellationToken);
        }
        else
        {
            await _db.Database.EnsureCreatedAsync(cancellationToken);
        }
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await SeedRolesAsync(cancellationToken);
        await SeedUsersAsync(cancellationToken);
        await SeedFlightsAsync(cancellationToken);
    }

    private async Task SeedRolesAsync(CancellationToken cancellationToken)
    {
        if (await _db.Roles.AnyAsync(cancellationToken))
        {
            return;
        }

        _db.Roles.AddRange(
            new Role { Code = RoleCodes.Moderator },
            new Role { Code = RoleCodes.User });

        await _db.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Seeded roles: {Roles}", new[] { RoleCodes.Moderator, RoleCodes.User });
    }

    private async Task SeedUsersAsync(CancellationToken cancellationToken)
    {
        if (await _db.Users.AnyAsync(cancellationToken))
        {
            return;
        }

        var moderator = await _db.Roles.FirstAsync(r => r.Code == RoleCodes.Moderator, cancellationToken);
        var user = await _db.Roles.FirstAsync(r => r.Code == RoleCodes.User, cancellationToken);

        _db.Users.AddRange(
            new User { Username = "admin", PasswordHash = _hasher.Hash("admin"), RoleId = moderator.Id },
            new User { Username = "user", PasswordHash = _hasher.Hash("user"), RoleId = user.Id });

        await _db.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Seeded users: admin/Moderator, user/User");
    }

    private async Task SeedFlightsAsync(CancellationToken cancellationToken)
    {
        if (await _db.Flights.AnyAsync(cancellationToken))
        {
            return;
        }

        var now = DateTimeOffset.UtcNow;
        _db.Flights.AddRange(
            new Flight { Origin = "ALA", Destination = "NQZ", Departure = now.AddHours(2), Arrival = now.AddHours(4), Status = FlightStatus.InTime },
            new Flight { Origin = "NQZ", Destination = "IST", Departure = now.AddHours(5), Arrival = now.AddHours(11), Status = FlightStatus.Delayed },
            new Flight { Origin = "ALA", Destination = "DXB", Departure = now.AddHours(1), Arrival = now.AddHours(6), Status = FlightStatus.InTime });

        await _db.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Seeded sample flights.");
    }
}
