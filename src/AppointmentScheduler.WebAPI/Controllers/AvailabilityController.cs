using AppointmentScheduler.Application.Availability.Commands.CreateAvailabilitySlot;
using AppointmentScheduler.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppointmentScheduler.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AvailabilityController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IUnitOfWork _unitOfWork;

    public AvailabilityController(IMediator mediator, IUnitOfWork unitOfWork)
    {
        _mediator = mediator;
        _unitOfWork = unitOfWork;
    }

    /// <summary>Get availability slots for a provider</summary>
    [HttpGet("provider/{providerId:guid}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProviderAvailability(Guid providerId, CancellationToken cancellationToken)
    {
        var slots = await _unitOfWork.AvailabilitySlots.FindAsync(
            s => s.ProviderId == providerId && s.IsActive, cancellationToken);
        return Ok(slots.Select(s => new
        {
            s.Id, s.DayOfWeek, s.StartTime, s.EndTime, s.SlotDurationMinutes, s.IsActive
        }));
    }

    /// <summary>Create an availability slot (Provider only)</summary>
    [HttpPost]
    [Authorize(Roles = "Provider")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Create([FromBody] CreateAvailabilitySlotCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetProviderAvailability), new { providerId = result.ProviderId }, result);
    }

    /// <summary>Deactivate an availability slot (Provider only)</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Provider")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var slot = await _unitOfWork.AvailabilitySlots.GetByIdAsync(id, cancellationToken);
        if (slot is null) return NotFound();

        slot.IsActive = false;
        slot.UpdatedAt = DateTime.UtcNow;
        _unitOfWork.AvailabilitySlots.Update(slot);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return NoContent();
    }
}
