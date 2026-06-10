using AppointmentScheduler.Application.Common.Exceptions;
using AppointmentScheduler.Application.Common.Interfaces;
using AppointmentScheduler.Application.Services.DTOs;
using AppointmentScheduler.Domain.Entities;
using AppointmentScheduler.Domain.Enums;
using AppointmentScheduler.Domain.Interfaces;
using MediatR;

namespace AppointmentScheduler.Application.Services.Commands.CreateService;

public class CreateServiceCommandHandler : IRequestHandler<CreateServiceCommand, ServiceDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;

    public CreateServiceCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<ServiceDto> Handle(CreateServiceCommand request, CancellationToken cancellationToken)
    {
        var providerId = _currentUser.UserId ?? throw new ForbiddenAccessException();

        var provider = await _unitOfWork.Users.GetByIdAsync(providerId, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.User), providerId);

        if (provider.Role != UserRole.Provider)
            throw new ForbiddenAccessException("Only providers can create services.");

        var service = new Service
        {
            Name = request.Name,
            Description = request.Description,
            DurationMinutes = request.DurationMinutes,
            Price = request.Price,
            ProviderId = providerId
        };

        await _unitOfWork.Services.AddAsync(service, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new ServiceDto(service.Id, service.Name, service.Description,
            service.DurationMinutes, service.Price, service.IsActive,
            service.ProviderId, provider.FullName, service.CreatedAt);
    }
}
