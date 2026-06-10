namespace AppointmentScheduler.Application.Services.DTOs;

public record ServiceDto(
    Guid Id,
    string Name,
    string? Description,
    int DurationMinutes,
    decimal Price,
    bool IsActive,
    Guid ProviderId,
    string ProviderName,
    DateTime CreatedAt
);
