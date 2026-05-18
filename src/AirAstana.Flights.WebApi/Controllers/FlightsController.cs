using AirAstana.Flights.Application.Flights.Commands.CreateFlight;
using AirAstana.Flights.Application.Flights.Commands.UpdateFlightStatus;
using AirAstana.Flights.Application.Flights.Dtos;
using AirAstana.Flights.Application.Flights.Queries.GetFlights;
using AirAstana.Flights.Domain.Entities;
using AirAstana.Flights.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AirAstana.Flights.WebApi.Controllers;

[ApiController]
[Authorize]
[Route("api/flights")]
public class FlightsController : ControllerBase
{
    private readonly IMediator _mediator;

    public FlightsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<FlightDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<FlightDto>>> Get(
        [FromQuery] string? origin,
        [FromQuery] string? destination,
        CancellationToken cancellationToken)
        => Ok(await _mediator.Send(new GetFlightsQuery(origin, destination), cancellationToken));

    [HttpPost]
    [Authorize(Roles = RoleCodes.Moderator)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<int>> Create([FromBody] CreateFlightCommand command, CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id }, id);
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = RoleCodes.Moderator)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStatus(
        [FromRoute] int id,
        [FromBody] UpdateFlightStatusRequest request,
        CancellationToken cancellationToken)
    {
        await _mediator.Send(new UpdateFlightStatusCommand(id, request.Status), cancellationToken);
        return NoContent();
    }
}

public record UpdateFlightStatusRequest(FlightStatus Status);
