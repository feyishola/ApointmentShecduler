using AppointmentScheduler.Application.Common.Exceptions;
using AppointmentScheduler.Application.Common.Interfaces;
using AppointmentScheduler.Application.Users.DTOs;
using AppointmentScheduler.Domain.Interfaces;
using MediatR;

namespace AppointmentScheduler.Application.Users.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITokenService _tokenService;
    private readonly IPasswordHasher _passwordHasher;

    public LoginCommandHandler(IUnitOfWork unitOfWork, ITokenService tokenService, IPasswordHasher passwordHasher)
    {
        _unitOfWork = unitOfWork;
        _tokenService = tokenService;
        _passwordHasher = passwordHasher;
    }

    public async Task<AuthResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.FindOneAsync(u => u.Email == request.Email.ToLower(), cancellationToken);

        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
            throw new ValidationException([new FluentValidation.Results.ValidationFailure("Credentials", "Invalid email or password.")]);

        if (!user.IsActive)
            throw new ForbiddenAccessException("Your account is inactive. Please contact support.");

        var token = _tokenService.GenerateToken(user);
        return new AuthResponse(user.Id, user.FirstName, user.LastName, user.Email, user.Role.ToString(), token);
    }
}
