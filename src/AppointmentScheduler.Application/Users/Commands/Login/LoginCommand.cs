using AppointmentScheduler.Application.Users.DTOs;
using MediatR;

namespace AppointmentScheduler.Application.Users.Commands.Login;

public record LoginCommand(string Email, string Password) : IRequest<AuthResponse>;
