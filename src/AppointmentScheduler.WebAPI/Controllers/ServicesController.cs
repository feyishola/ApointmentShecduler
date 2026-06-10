using AppointmentScheduler.Application.Services.Commands.CreateService;
using AppointmentScheduler.Application.Services.Commands.DeleteService;
using AppointmentScheduler.Application.Services.Commands.UpdateService;
using AppointmentScheduler.Application.Services.Queries.GetServiceById;
using AppointmentScheduler.Application.Services.Queries.GetServices;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppointmentScheduler.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServicesController : ControllerBase
{
    private readonly IMediator _mediator;

    public ServicesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>Get all active services, optionally filtered by provider</summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] Guid? providerId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetServicesQuery(providerId), cancellationToken);
        return Ok(result);
    }

    /// <summary>Get a service by ID</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetServiceByIdQuery(id), cancellationToken);
        return Ok(result);
    }

    /// <summary>Create a new service (Provider only)</summary>
    [HttpPost]
    [Authorize(Roles = "Provider")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Create([FromBody] CreateServiceCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>Update a service (Provider only)</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Provider")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateServiceRequest request, CancellationToken cancellationToken)
    {
        var command = new UpdateServiceCommand(id, request.Name, request.Description,
            request.DurationMinutes, request.Price, request.IsActive);
        var result = await _mediator.Send(command, cancellationToken);
        return Ok(result);
    }

    /// <summary>Delete a service (Provider only)</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Provider")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new DeleteServiceCommand(id), cancellationToken);
        return NoContent();
    }
}

public record UpdateServiceRequest(string Name, string? Description, int DurationMinutes, decimal Price, bool IsActive);
