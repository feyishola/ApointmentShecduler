using AppointmentScheduler.Application.Availability.DTOs;
using MediatR;

namespace AppointmentScheduler.Application.Availability.Commands.CreateAvailabilitySlot;

public record CreateAvailabilitySlotCommand(
    DayOfWeek DayOfWeek,
    TimeOnly StartTime,
    TimeOnly EndTime,
    int SlotDurationMinutes
) : IRequest<AvailabilitySlotDto>;
