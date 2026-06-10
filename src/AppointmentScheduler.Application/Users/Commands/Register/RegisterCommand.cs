using AppointmentScheduler.Application.Users.DTOs;
using AppointmentScheduler.Domain.Enums;
using MediatR;

namespace AppointmentScheduler.Application.Users.Commands.Register;

public record RegisterCommand(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    string? PhoneNumber,
    UserRole Role
) : IRequest<AuthResponse>;
