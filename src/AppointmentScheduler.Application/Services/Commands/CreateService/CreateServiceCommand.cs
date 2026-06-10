using AppointmentScheduler.Application.Services.DTOs;
using MediatR;

namespace AppointmentScheduler.Application.Services.Commands.CreateService;

public record CreateServiceCommand(
    string Name,
    string? Description,
    int DurationMinutes,
    decimal Price
) : IRequest<ServiceDto>;
