using AppointmentScheduler.Application.Services.DTOs;
using MediatR;

namespace AppointmentScheduler.Application.Services.Queries.GetServiceById;

public record GetServiceByIdQuery(Guid ServiceId) : IRequest<ServiceDto>;
