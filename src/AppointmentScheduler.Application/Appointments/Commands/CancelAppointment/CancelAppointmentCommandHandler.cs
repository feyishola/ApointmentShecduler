using AppointmentScheduler.Application.Common.Exceptions;
using AppointmentScheduler.Application.Common.Interfaces;
using AppointmentScheduler.Domain.Enums;
using AppointmentScheduler.Domain.Interfaces;
using MediatR;

namespace AppointmentScheduler.Application.Appointments.Commands.CancelAppointment;

public class CancelAppointmentCommandHandler : IRequestHandler<CancelAppointmentCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IEmailService _emailService;
    private readonly ICacheService _cacheService;
    private readonly IDateTimeService _dateTimeService;

    public CancelAppointmentCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser,
        IEmailService emailService, ICacheService cacheService, IDateTimeService dateTimeService)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _emailService = emailService;
        _cacheService = cacheService;
        _dateTimeService = dateTimeService;
    }

    public async Task Handle(CancelAppointmentCommand request, CancellationToken cancellationToken)
    {
        var appointment = await _unitOfWork.Appointments.GetByIdAsync(request.AppointmentId, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.Appointment), request.AppointmentId);

        var userId = _currentUser.UserId ?? throw new ForbiddenAccessException();

        if (appointment.CustomerId != userId && appointment.ProviderId != userId)
            throw new ForbiddenAccessException("You are not authorized to cancel this appointment.");

        if (appointment.Status == AppointmentStatus.Cancelled)
            throw new ConflictException("Appointment is already cancelled.");

        if (appointment.Status == AppointmentStatus.Completed)
            throw new ConflictException("Cannot cancel a completed appointment.");

        var hoursUntilAppointment = (appointment.StartTime - _dateTimeService.UtcNow).TotalHours;
        if (hoursUntilAppointment < 2 && appointment.CustomerId == userId)
            throw new ConflictException("Appointments cannot be cancelled less than 2 hours before the scheduled time.");

        appointment.Status = AppointmentStatus.Cancelled;
        appointment.CancellationReason = request.Reason;
        appointment.CancelledAt = _dateTimeService.UtcNow;
        appointment.UpdatedAt = _dateTimeService.UtcNow;

        _unitOfWork.Appointments.Update(appointment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _cacheService.RemoveByPatternAsync($"available-slots:{appointment.ProviderId}:*", cancellationToken);

        var customer = await _unitOfWork.Users.GetByIdAsync(appointment.CustomerId, cancellationToken);
        var service = await _unitOfWork.Services.GetByIdAsync(appointment.ServiceId, cancellationToken);

        if (customer != null && service != null)
        {
            await _emailService.SendAppointmentCancellationAsync(
                customer.Email, customer.FullName, service.Name,
                appointment.StartTime, request.Reason, cancellationToken);
        }
    }
}
