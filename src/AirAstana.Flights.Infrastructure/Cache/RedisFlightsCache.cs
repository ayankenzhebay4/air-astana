using System.Text.Json;
using AirAstana.Flights.Application.Common.Interfaces;
using AirAstana.Flights.Application.Flights.Dtos;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AirAstana.Flights.Infrastructure.Cache;

public class CacheSettings
{
    public const string SectionName = "Cache";
    public int FlightsTtlMinutes { get; set; } = 30;
    public string FlightsKey { get; set; } = "flights:all";
}

public class RedisFlightsCache : IFlightsCache
{
    private readonly IDistributedCache _cache;
    private readonly CacheSettings _settings;
    private readonly ILogger<RedisFlightsCache> _logger;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public RedisFlightsCache(
        IDistributedCache cache,
        IOptions<CacheSettings> settings,
        ILogger<RedisFlightsCache> logger)
    {
        _cache = cache;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<IReadOnlyList<FlightDto>?> GetAsync(CancellationToken cancellationToken)
    {
        var bytes = await _cache.GetAsync(_settings.FlightsKey, cancellationToken);
        if (bytes is null || bytes.Length == 0)
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<List<FlightDto>>(bytes, JsonOptions);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Failed to deserialize flights cache; treating as miss.");
            await _cache.RemoveAsync(_settings.FlightsKey, cancellationToken);
            return null;
        }
    }

    public async Task SetAsync(IReadOnlyList<FlightDto> flights, CancellationToken cancellationToken)
    {
        var bytes = JsonSerializer.SerializeToUtf8Bytes(flights, JsonOptions);
        var options = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(_settings.FlightsTtlMinutes)
        };
        await _cache.SetAsync(_settings.FlightsKey, bytes, options, cancellationToken);
    }

    public Task InvalidateAsync(CancellationToken cancellationToken)
        => _cache.RemoveAsync(_settings.FlightsKey, cancellationToken);
}
