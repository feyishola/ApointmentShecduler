using AppointmentScheduler.Application.Common.Exceptions;
using AppointmentScheduler.Application.Common.Interfaces;
using AppointmentScheduler.Domain.Interfaces;
using MediatR;

namespace AppointmentScheduler.Application.Services.Commands.DeleteService;

public class DeleteServiceCommandHandler : IRequestHandler<DeleteServiceCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;

    public DeleteServiceCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task Handle(DeleteServiceCommand request, CancellationToken cancellationToken)
    {
        var service = await _unitOfWork.Services.GetByIdAsync(request.ServiceId, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.Service), request.ServiceId);

        var providerId = _currentUser.UserId ?? throw new ForbiddenAccessException();
        if (service.ProviderId != providerId)
            throw new ForbiddenAccessException("You can only delete your own services.");

        _unitOfWork.Services.Remove(service);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
