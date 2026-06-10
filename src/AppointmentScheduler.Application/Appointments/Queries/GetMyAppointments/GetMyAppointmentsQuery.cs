using AppointmentScheduler.Application.Appointments.DTOs;
using AppointmentScheduler.Domain.Enums;
using MediatR;

namespace AppointmentScheduler.Application.Appointments.Queries.GetMyAppointments;

public record GetMyAppointmentsQuery(
    AppointmentStatus? Status = null,
    bool UpcomingOnly = false
) : IRequest<IReadOnlyList<AppointmentDto>>;
