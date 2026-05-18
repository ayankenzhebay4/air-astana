using AirAstana.Flights.Application.Common.Interfaces;
using AirAstana.Flights.Application.Flights.Dtos;
using AirAstana.Flights.Application.Flights.Queries.GetFlights;
using AirAstana.Flights.Application.UnitTests.Common;
using AirAstana.Flights.Domain.Entities;
using AirAstana.Flights.Domain.Enums;
using FluentAssertions;
using Moq;

namespace AirAstana.Flights.Application.UnitTests.Flights;

public class GetFlightsQueryHandlerTests
{
    private readonly Mock<IFlightsCache> _cache = new();

    [Fact]
    public async Task Returns_from_cache_when_present()
    {
        var cached = new List<FlightDto>
        {
            new() { Id = 1, Origin = "ALA", Destination = "NQZ", Arrival = DateTimeOffset.UtcNow.AddHours(2), Status = FlightStatus.InTime },
            new() { Id = 2, Origin = "ALA", Destination = "NQZ", Arrival = DateTimeOffset.UtcNow.AddHours(1), Status = FlightStatus.Delayed }
        };
        _cache.Setup(c => c.GetAsync(It.IsAny<CancellationToken>())).ReturnsAsync(cached);

        await using var db = TestDbContext.CreateInMemory();
        var handler = new GetFlightsQueryHandler(db, _cache.Object);

        var result = await handler.Handle(new GetFlightsQuery(null, null), CancellationToken.None);

        result.Should().HaveCount(2);
        result.Select(f => f.Id).Should().ContainInOrder(2, 1);
        _cache.Verify(c => c.SetAsync(It.IsAny<IReadOnlyList<FlightDto>>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Loads_from_db_and_caches_on_miss()
    {
        await using var db = TestDbContext.CreateInMemory();
        db.Flights.AddRange(
            new Flight { Origin = "ALA", Destination = "DXB", Arrival = DateTimeOffset.UtcNow.AddHours(3), Status = FlightStatus.InTime },
            new Flight { Origin = "NQZ", Destination = "IST", Arrival = DateTimeOffset.UtcNow.AddHours(1), Status = FlightStatus.InTime });
        await db.SaveChangesAsync();

        _cache.Setup(c => c.GetAsync(It.IsAny<CancellationToken>())).ReturnsAsync((IReadOnlyList<FlightDto>?)null);

        var handler = new GetFlightsQueryHandler(db, _cache.Object);
        var result = await handler.Handle(new GetFlightsQuery(null, null), CancellationToken.None);

        result.Should().HaveCount(2);
        _cache.Verify(c => c.SetAsync(It.IsAny<IReadOnlyList<FlightDto>>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Filters_by_origin_and_destination()
    {
        var now = DateTimeOffset.UtcNow;
        var cached = new List<FlightDto>
        {
            new() { Id = 1, Origin = "ALA", Destination = "NQZ", Arrival = now.AddHours(1) },
            new() { Id = 2, Origin = "ALA", Destination = "DXB", Arrival = now.AddHours(2) },
            new() { Id = 3, Origin = "NQZ", Destination = "IST", Arrival = now.AddHours(3) }
        };
        _cache.Setup(c => c.GetAsync(It.IsAny<CancellationToken>())).ReturnsAsync(cached);

        await using var db = TestDbContext.CreateInMemory();
        var handler = new GetFlightsQueryHandler(db, _cache.Object);

        var byOrigin = await handler.Handle(new GetFlightsQuery("ALA", null), CancellationToken.None);
        byOrigin.Should().HaveCount(2).And.OnlyContain(f => f.Origin == "ALA");

        var byBoth = await handler.Handle(new GetFlightsQuery("ALA", "DXB"), CancellationToken.None);
        byBoth.Should().ContainSingle(f => f.Id == 2);
    }

    [Fact]
    public async Task Sorts_by_arrival()
    {
        var now = DateTimeOffset.UtcNow;
        var cached = new List<FlightDto>
        {
            new() { Id = 1, Arrival = now.AddHours(3) },
            new() { Id = 2, Arrival = now.AddHours(1) },
            new() { Id = 3, Arrival = now.AddHours(2) }
        };
        _cache.Setup(c => c.GetAsync(It.IsAny<CancellationToken>())).ReturnsAsync(cached);

        await using var db = TestDbContext.CreateInMemory();
        var handler = new GetFlightsQueryHandler(db, _cache.Object);

        var result = await handler.Handle(new GetFlightsQuery(null, null), CancellationToken.None);
        result.Select(f => f.Id).Should().ContainInOrder(2, 3, 1);
    }
}
