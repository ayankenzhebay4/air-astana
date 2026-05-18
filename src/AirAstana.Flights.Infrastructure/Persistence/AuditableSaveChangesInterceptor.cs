using AirAstana.Flights.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;

namespace AirAstana.Flights.Infrastructure.Persistence;

public class AuditableSaveChangesInterceptor : SaveChangesInterceptor
{
    private readonly ICurrentUserService _currentUser;
    private readonly ILogger<AuditableSaveChangesInterceptor> _logger;

    public AuditableSaveChangesInterceptor(
        ICurrentUserService currentUser,
        ILogger<AuditableSaveChangesInterceptor> logger)
    {
        _currentUser = currentUser;
        _logger = logger;
    }

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        LogChanges(eventData);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        LogChanges(eventData);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void LogChanges(DbContextEventData eventData)
    {
        var context = eventData.Context;
        if (context is null)
        {
            return;
        }

        var user = _currentUser.Username ?? "anonymous";
        var timestamp = DateTimeOffset.UtcNow;

        foreach (var entry in context.ChangeTracker.Entries())
        {
            if (entry.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            {
                _logger.LogInformation(
                    "DB change by {User} at {Timestamp:o}: {State} {Entity} (key={Key})",
                    user,
                    timestamp,
                    entry.State,
                    entry.Entity.GetType().Name,
                    entry.Metadata.FindPrimaryKey()?.Properties
                        .Select(p => entry.Property(p.Name).CurrentValue)
                        .FirstOrDefault());
            }
        }
    }
}
