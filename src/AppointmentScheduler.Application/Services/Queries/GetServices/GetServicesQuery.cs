using AppointmentScheduler.Application.Services.DTOs;
using MediatR;

namespace AppointmentScheduler.Application.Services.Queries.GetServices;

public record GetServicesQuery(Guid? ProviderId = null) : IRequest<IReadOnlyList<ServiceDto>>;
