using AppointmentScheduler.Application.Services.DTOs;
using AppointmentScheduler.Domain.Entities;
using AppointmentScheduler.Domain.Interfaces;
using MediatR;

namespace AppointmentScheduler.Application.Services.Queries.GetServices;

public class GetServicesQueryHandler : IRequestHandler<GetServicesQuery, IReadOnlyList<ServiceDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetServicesQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<ServiceDto>> Handle(GetServicesQuery request, CancellationToken cancellationToken)
    {
        IReadOnlyList<Service> services;

        if (request.ProviderId.HasValue)
            services = await _unitOfWork.Services.FindAsync(s => s.ProviderId == request.ProviderId.Value && s.IsActive, cancellationToken);
        else
            services = await _unitOfWork.Services.FindAsync(s => s.IsActive, cancellationToken);

        var result = new List<ServiceDto>();
        foreach (var s in services)
        {
            var provider = await _unitOfWork.Users.GetByIdAsync(s.ProviderId, cancellationToken);
            result.Add(new ServiceDto(s.Id, s.Name, s.Description, s.DurationMinutes, s.Price,
                s.IsActive, s.ProviderId, provider?.FullName ?? string.Empty, s.CreatedAt));
        }

        return result.AsReadOnly();
    }
}
