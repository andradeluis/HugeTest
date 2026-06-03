using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using PreArrivalCheckIn.Application.Reservations.Dtos;
using PreArrivalCheckIn.Application.Reservations.GetProfile;
using PreArrivalCheckIn.Application.Reservations.GetStatus;
using PreArrivalCheckIn.Application.Reservations.MarkReady;
using PreArrivalCheckIn.Application.Reservations.UpdateProfile;

namespace PreArrivalCheckIn.Api.Controllers;

[ApiController]
[Route("api/pre-arrival")]
public sealed class PreArrivalController(ISender mediator) : ControllerBase
{
    [HttpGet("{reservationCode}/status")]
    [ProducesResponseType(typeof(PreArrivalStatusDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PreArrivalStatusDto>> GetStatus(
        string reservationCode,
        CancellationToken cancellationToken)
    {
        var query = new GetReservationStatusQuery(Normalize(reservationCode));
        return Ok(await mediator.Send(query, cancellationToken));
    }

    [HttpGet("{reservationCode}/profile")]
    [ProducesResponseType(typeof(PreArrivalProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PreArrivalProfileDto>> GetProfile(
        string reservationCode,
        CancellationToken cancellationToken)
    {
        var query = new GetReservationProfileQuery(Normalize(reservationCode));
        return Ok(await mediator.Send(query, cancellationToken));
    }

    [HttpPut("{reservationCode}/profile")]
    [ProducesResponseType(typeof(PreArrivalProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PreArrivalProfileDto>> UpdateProfile(
        string reservationCode,
        [FromBody] UpdateReservationProfileCommand? command,
        CancellationToken cancellationToken)
    {
        if (command is null)
        {
            throw new ValidationException("A request body is required.");
        }

        var withCode = command with { ReservationCode = Normalize(reservationCode) };
        return Ok(await mediator.Send(withCode, cancellationToken));
    }

    [HttpPost("{reservationCode}/ready")]
    [ProducesResponseType(typeof(PreArrivalStatusDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PreArrivalStatusDto>> MarkReady(
        string reservationCode,
        CancellationToken cancellationToken)
    {
        var command = new MarkReadyForArrivalCommand(Normalize(reservationCode));
        return Ok(await mediator.Send(command, cancellationToken));
    }

    private static string Normalize(string? reservationCode)
    {
        return reservationCode?.Trim().ToUpperInvariant() ?? string.Empty;
    }

}
