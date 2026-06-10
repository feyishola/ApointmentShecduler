using AppointmentScheduler.Application.Appointments.DTOs;
using MediatR;

namespace AppointmentScheduler.Application.Appointments.Queries.GetAvailableSlots;

public record GetAvailableSlotsQuery(
    Guid ServiceId,
    DateOnly Date
) : IRequest<IReadOnlyList<AvailableSlotDto>>;
