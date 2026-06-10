using AppointmentScheduler.Application.Appointments.DTOs;
using AppointmentScheduler.Application.Common.Exceptions;
using AppointmentScheduler.Application.Common.Interfaces;
using AppointmentScheduler.Domain.Entities;
using AppointmentScheduler.Domain.Enums;
using AppointmentScheduler.Domain.Interfaces;
using MediatR;

namespace AppointmentScheduler.Application.Appointments.Queries.GetMyAppointments;

public class GetMyAppointmentsQueryHandler : IRequestHandler<GetMyAppointmentsQuery, IReadOnlyList<AppointmentDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IDateTimeService _dateTimeService;

    public GetMyAppointmentsQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser,
        IDateTimeService dateTimeService)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _dateTimeService = dateTimeService;
    }

    public async Task<IReadOnlyList<AppointmentDto>> Handle(GetMyAppointmentsQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.UserId ?? throw new ForbiddenAccessException();
        var user = await _unitOfWork.Users.GetByIdAsync(userId, cancellationToken)
            ?? throw new NotFoundException(nameof(User), userId);

        IReadOnlyList<Appointment> appointments;
        var now = _dateTimeService.UtcNow;

        if (user.Role == UserRole.Provider)
        {
            appointments = await _unitOfWork.Appointments.FindAsync(a =>
                a.ProviderId == userId &&
                (request.Status == null || a.Status == request.Status) &&
                (!request.UpcomingOnly || a.StartTime > now), cancellationToken);
        }
        else
        {
            appointments = await _unitOfWork.Appointments.FindAsync(a =>
                a.CustomerId == userId &&
                (request.Status == null || a.Status == request.Status) &&
                (!request.UpcomingOnly || a.StartTime > now), cancellationToken);
        }

        var result = new List<AppointmentDto>();
        foreach (var a in appointments.OrderBy(x => x.StartTime))
        {
            var customer = await _unitOfWork.Users.GetByIdAsync(a.CustomerId, cancellationToken);
            var provider = await _unitOfWork.Users.GetByIdAsync(a.ProviderId, cancellationToken);
            var service = await _unitOfWork.Services.GetByIdAsync(a.ServiceId, cancellationToken);

            if (customer == null || provider == null || service == null) continue;

            result.Add(new AppointmentDto(a.Id, a.CustomerId, customer.FullName, customer.Email,
                a.ProviderId, provider.FullName, a.ServiceId, service.Name,
                service.DurationMinutes, service.Price, a.StartTime, a.EndTime,
                a.Status, a.Notes, a.CancellationReason, a.CreatedAt));
        }

        return result.AsReadOnly();
    }
}
