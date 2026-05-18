using AirAstana.Flights.Domain.Common;
using AirAstana.Flights.Domain.Enums;

namespace AirAstana.Flights.Domain.Entities;

public class Flight : BaseEntity
{
    public string Origin { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public DateTimeOffset Departure { get; set; }
    public DateTimeOffset Arrival { get; set; }
    public FlightStatus Status { get; set; }
}
