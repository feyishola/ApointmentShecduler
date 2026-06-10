using MediatR;

namespace AppointmentScheduler.Application.Services.Commands.DeleteService;

public record DeleteServiceCommand(Guid ServiceId) : IRequest;
