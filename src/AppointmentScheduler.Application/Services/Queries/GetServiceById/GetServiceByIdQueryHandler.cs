using AppointmentScheduler.Application.Common.Exceptions;
using AppointmentScheduler.Application.Services.DTOs;
using AppointmentScheduler.Domain.Interfaces;
using MediatR;

namespace AppointmentScheduler.Application.Services.Queries.GetServiceById;

public class GetServiceByIdQueryHandler : IRequestHandler<GetServiceByIdQuery, ServiceDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetServiceByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ServiceDto> Handle(GetServiceByIdQuery request, CancellationToken cancellationToken)
    {
        var service = await _unitOfWork.Services.GetByIdAsync(request.ServiceId, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.Service), request.ServiceId);

        var provider = await _unitOfWork.Users.GetByIdAsync(service.ProviderId, cancellationToken);
        return new ServiceDto(service.Id, service.Name, service.Description,
            service.DurationMinutes, service.Price, service.IsActive,
            service.ProviderId, provider?.FullName ?? string.Empty, service.CreatedAt);
    }
}
