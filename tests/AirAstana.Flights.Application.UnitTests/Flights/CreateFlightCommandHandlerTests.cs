using AirAstana.Flights.Application.Common.Interfaces;
using AirAstana.Flights.Application.Flights.Commands.CreateFlight;
using AirAstana.Flights.Application.UnitTests.Common;
using AirAstana.Flights.Domain.Enums;
using FluentAssertions;
using Moq;

namespace AirAstana.Flights.Application.UnitTests.Flights;

public class CreateFlightCommandHandlerTests
{
    [Fact]
    public async Task Persists_flight_and_invalidates_cache()
    {
        await using var db = TestDbContext.CreateInMemory();
        var cache = new Mock<IFlightsCache>();
        var handler = new CreateFlightCommandHandler(db, cache.Object);

        var departure = DateTimeOffset.UtcNow.AddHours(1);
        var arrival = departure.AddHours(2);
        var id = await handler.Handle(
            new CreateFlightCommand("ALA", "NQZ", departure, arrival, FlightStatus.InTime),
            CancellationToken.None);

        id.Should().BeGreaterThan(0);
        db.Flights.Should().ContainSingle(f => f.Id == id && f.Origin == "ALA" && f.Destination == "NQZ");
        cache.Verify(c => c.InvalidateAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
