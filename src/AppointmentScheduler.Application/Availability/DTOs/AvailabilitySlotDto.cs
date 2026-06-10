namespace AppointmentScheduler.Application.Availability.DTOs;

public record AvailabilitySlotDto(
    Guid Id,
    Guid ProviderId,
    string ProviderName,
    DayOfWeek DayOfWeek,
    TimeOnly StartTime,
    TimeOnly EndTime,
    int SlotDurationMinutes,
    bool IsActive
);
