using AppointmentScheduler.Application.Services.DTOs;
using MediatR;

namespace AppointmentScheduler.Application.Services.Commands.UpdateService;

public record UpdateServiceCommand(
    Guid ServiceId,
    string Name,
    string? Description,
    int DurationMinutes,
    decimal Price,
    bool IsActive
) : IRequest<ServiceDto>;
