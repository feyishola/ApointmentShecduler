using AppointmentScheduler.Application.Appointments.Commands.BookAppointment;
using AppointmentScheduler.Application.Appointments.Commands.CancelAppointment;
using AppointmentScheduler.Application.Appointments.Queries.GetAvailableSlots;
using AppointmentScheduler.Application.Appointments.Queries.GetMyAppointments;
using AppointmentScheduler.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppointmentScheduler.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AppointmentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AppointmentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>Get available time slots for a service on a specific date</summary>
    [HttpGet("available-slots")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAvailableSlots(
        [FromQuery] Guid serviceId,
        [FromQuery] DateOnly date,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAvailableSlotsQuery(serviceId, date), cancellationToken);
        return Ok(result);
    }

    /// <summary>Get my appointments (Customer sees their bookings, Provider sees their schedule)</summary>
    [HttpGet("my")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyAppointments(
        [FromQuery] AppointmentStatus? status,
        [FromQuery] bool upcomingOnly = false,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetMyAppointmentsQuery(status, upcomingOnly), cancellationToken);
        return Ok(result);
    }

    /// <summary>Book an appointment (Customer only)</summary>
    [HttpPost]
    [Authorize(Roles = "Customer")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Book([FromBody] BookAppointmentCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetMyAppointments), new { id = result.Id }, result);
    }

    /// <summary>Cancel an appointment</summary>
    [HttpPatch("{id:guid}/cancel")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Cancel(Guid id, [FromBody] CancelRequest request, CancellationToken cancellationToken)
    {
        await _mediator.Send(new CancelAppointmentCommand(id, request.Reason), cancellationToken);
        return NoContent();
    }
}

public record CancelRequest(string? Reason);
