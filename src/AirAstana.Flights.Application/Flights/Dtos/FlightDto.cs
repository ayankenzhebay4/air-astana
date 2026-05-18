using AirAstana.Flights.Domain.Entities;
using AirAstana.Flights.Domain.Enums;

namespace AirAstana.Flights.Application.Flights.Dtos;

public class FlightDto
{
    public int Id { get; set; }
    public string Origin { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public DateTimeOffset Departure { get; set; }
    public DateTimeOffset Arrival { get; set; }
    public FlightStatus Status { get; set; }

    public static FlightDto FromEntity(Flight flight) => new()
    {
        Id = flight.Id,
        Origin = flight.Origin,
        Destination = flight.Destination,
        Departure = flight.Departure,
        Arrival = flight.Arrival,
        Status = flight.Status
    };
}
