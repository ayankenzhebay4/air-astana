using AirAstana.Flights.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AirAstana.Flights.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Flight> Flights { get; }
    DbSet<User> Users { get; }
    DbSet<Role> Roles { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
