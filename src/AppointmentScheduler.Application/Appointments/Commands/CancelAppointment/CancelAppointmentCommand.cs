using MediatR;

namespace AppointmentScheduler.Application.Appointments.Commands.CancelAppointment;

public record CancelAppointmentCommand(Guid AppointmentId, string? Reason) : IRequest;
