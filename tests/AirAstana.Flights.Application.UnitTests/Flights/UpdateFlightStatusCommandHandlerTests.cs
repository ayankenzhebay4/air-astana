using AirAstana.Flights.Application.Common.Exceptions;
using AirAstana.Flights.Application.Common.Interfaces;
using AirAstana.Flights.Application.Flights.Commands.UpdateFlightStatus;
using AirAstana.Flights.Application.UnitTests.Common;
using AirAstana.Flights.Domain.Entities;
using AirAstana.Flights.Domain.Enums;
using FluentAssertions;
using Moq;

namespace AirAstana.Flights.Application.UnitTests.Flights;

public class UpdateFlightStatusCommandHandlerTests
{
    [Fact]
    public async Task Updates_status_and_invalidates_cache()
    {
        await using var db = TestDbContext.CreateInMemory();
        var flight = new Flight
        {
            Origin = "ALA", Destination = "NQZ",
            Departure = DateTimeOffset.UtcNow, Arrival = DateTimeOffset.UtcNow.AddHours(2),
            Status = FlightStatus.InTime
        };
        db.Flights.Add(flight);
        await db.SaveChangesAsync();

        var cache = new Mock<IFlightsCache>();
        var handler = new UpdateFlightStatusCommandHandler(db, cache.Object);

        await handler.Handle(new UpdateFlightStatusCommand(flight.Id, FlightStatus.Delayed), CancellationToken.None);

        db.Flights.First(f => f.Id == flight.Id).Status.Should().Be(FlightStatus.Delayed);
        cache.Verify(c => c.InvalidateAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Throws_when_flight_missing()
    {
        await using var db = TestDbContext.CreateInMemory();
        var cache = new Mock<IFlightsCache>();
        var handler = new UpdateFlightStatusCommandHandler(db, cache.Object);

        var act = () => handler.Handle(new UpdateFlightStatusCommand(999, FlightStatus.Cancelled), CancellationToken.None);
        await act.Should().ThrowAsync<NotFoundException>();
        cache.Verify(c => c.InvalidateAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
