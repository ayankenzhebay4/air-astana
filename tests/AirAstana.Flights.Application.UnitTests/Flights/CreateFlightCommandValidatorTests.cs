using AirAstana.Flights.Application.Flights.Commands.CreateFlight;
using AirAstana.Flights.Domain.Enums;
using FluentAssertions;

namespace AirAstana.Flights.Application.UnitTests.Flights;

public class CreateFlightCommandValidatorTests
{
    private readonly CreateFlightCommandValidator _validator = new();

    [Fact]
    public async Task Valid_command_passes()
    {
        var dep = DateTimeOffset.UtcNow.AddHours(1);
        var arr = dep.AddHours(2);
        var result = await _validator.ValidateAsync(new CreateFlightCommand("ALA", "NQZ", dep, arr, FlightStatus.InTime));

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Arrival_must_be_after_departure()
    {
        var dep = DateTimeOffset.UtcNow.AddHours(3);
        var arr = dep.AddHours(-1);
        var result = await _validator.ValidateAsync(new CreateFlightCommand("ALA", "NQZ", dep, arr, FlightStatus.InTime));

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateFlightCommand.Arrival));
    }

    [Fact]
    public async Task Origin_and_destination_required()
    {
        var dep = DateTimeOffset.UtcNow;
        var arr = dep.AddHours(1);
        var result = await _validator.ValidateAsync(new CreateFlightCommand("", "", dep, arr, FlightStatus.InTime));

        result.IsValid.Should().BeFalse();
        result.Errors.Select(e => e.PropertyName).Should().Contain(new[] { "Origin", "Destination" });
    }
}
