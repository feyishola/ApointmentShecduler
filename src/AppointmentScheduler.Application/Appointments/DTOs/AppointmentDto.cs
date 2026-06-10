using AppointmentScheduler.Domain.Enums;

namespace AppointmentScheduler.Application.Appointments.DTOs;

public record AppointmentDto(
    Guid Id,
    Guid CustomerId,
    string CustomerName,
    string CustomerEmail,
    Guid ProviderId,
    string ProviderName,
    Guid ServiceId,
    string ServiceName,
    int ServiceDurationMinutes,
    decimal ServicePrice,
    DateTime StartTime,
    DateTime EndTime,
    AppointmentStatus Status,
    string? Notes,
    string? CancellationReason,
    DateTime CreatedAt
);

public record AvailableSlotDto(
    DateTime StartTime,
    DateTime EndTime,
    Guid ProviderId,
    string ProviderName
);
