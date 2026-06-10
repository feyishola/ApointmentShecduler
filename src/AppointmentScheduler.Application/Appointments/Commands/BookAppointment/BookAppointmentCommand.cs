using AppointmentScheduler.Application.Appointments.DTOs;
using MediatR;

namespace AppointmentScheduler.Application.Appointments.Commands.BookAppointment;

public record BookAppointmentCommand(
    Guid ServiceId,
    DateTime StartTime,
    string? Notes
) : IRequest<AppointmentDto>;
