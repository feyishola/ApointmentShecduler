using AppointmentScheduler.Application.Common.Exceptions;
using AppointmentScheduler.Application.Common.Interfaces;
using AppointmentScheduler.Application.Services.DTOs;
using AppointmentScheduler.Domain.Interfaces;
using MediatR;

namespace AppointmentScheduler.Application.Services.Commands.UpdateService;

public class UpdateServiceCommandHandler : IRequestHandler<UpdateServiceCommand, ServiceDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;

    public UpdateServiceCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<ServiceDto> Handle(UpdateServiceCommand request, CancellationToken cancellationToken)
    {
        var service = await _unitOfWork.Services.GetByIdAsync(request.ServiceId, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.Service), request.ServiceId);

        var providerId = _currentUser.UserId ?? throw new ForbiddenAccessException();
        if (service.ProviderId != providerId)
            throw new ForbiddenAccessException("You can only update your own services.");

        service.Name = request.Name;
        service.Description = request.Description;
        service.DurationMinutes = request.DurationMinutes;
        service.Price = request.Price;
        service.IsActive = request.IsActive;
        service.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Services.Update(service);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var provider = await _unitOfWork.Users.GetByIdAsync(service.ProviderId, cancellationToken);
        return new ServiceDto(service.Id, service.Name, service.Description,
            service.DurationMinutes, service.Price, service.IsActive,
            service.ProviderId, provider?.FullName ?? string.Empty, service.CreatedAt);
    }
}
