namespace AppointmentScheduler.Application.Users.DTOs;

public record AuthResponse(
    Guid UserId,
    string FirstName,
    string LastName,
    string Email,
    string Role,
    string Token
);
