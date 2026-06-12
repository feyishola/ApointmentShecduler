using AppointmentScheduler.Application.Appointments.DTOs;
using AppointmentScheduler.Application.Common.Exceptions;
using AppointmentScheduler.Application.Common.Interfaces;
using AppointmentScheduler.Domain.Entities;
using AppointmentScheduler.Domain.Enums;
using AppointmentScheduler.Domain.Interfaces;
using MediatR;

namespace AppointmentScheduler.Application.Appointments.Commands.BookAppointment;

public class BookAppointmentCommandHandler : IRequestHandler<BookAppointmentCommand, AppointmentDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;
    private readonly IEmailService _emailService;
    private readonly ICacheService _cacheService;

    public BookAppointmentCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser,
        IEmailService emailService, ICacheService cacheService)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _emailService = emailService;
        _cacheService = cacheService;
    }

    public async Task<AppointmentDto> Handle(BookAppointmentCommand request, CancellationToken cancellationToken)
    {
        var customerId = _currentUser.UserId ?? throw new ForbiddenAccessException();

        var customer = await _unitOfWork.Users.GetByIdAsync(customerId, cancellationToken)
            ?? throw new NotFoundException(nameof(User), customerId);

        if (customer.Role != UserRole.Customer)
            throw new ForbiddenAccessException("Only customers can book appointments.");

        var service = await _unitOfWork.Services.GetByIdAsync(request.ServiceId, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.Service), request.ServiceId);

        if (!service.IsActive)
            throw new ConflictException("This service is currently unavailable.");

        var endTime = request.StartTime.AddMinutes(service.DurationMinutes);

        var conflict = await _unitOfWork.Appointments.ExistsAsync(a =>
            a.ProviderId == service.ProviderId &&
            a.Status != AppointmentStatus.Cancelled &&
            a.StartTime < endTime &&
            a.EndTime > request.StartTime, cancellationToken);

        if (conflict)
            throw new ConflictException("The selected time slot is no longer available.");

        var provider = await _unitOfWork.Users.GetByIdAsync(service.ProviderId, cancellationToken)
            ?? throw new NotFoundException(nameof(User), service.ProviderId);

        var appointment = new Appointment
        {
            CustomerId = customerId,
            ProviderId = service.ProviderId,
            ServiceId = service.Id,
            StartTime = request.StartTime,
            EndTime = endTime,
            Notes = request.Notes,
            Status = AppointmentStatus.Confirmed
        };

        await _unitOfWork.Appointments.AddAsync(appointment, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _cacheService.RemoveByPatternAsync($"available-slots:{service.ProviderId}:*", cancellationToken);

        await _emailService.SendAppointmentConfirmationAsync(
            customer.Email, customer.FullName, service.Name, provider.FullName,
            appointment.StartTime, cancellationToken);

        return MapToDto(appointment, customer, provider, service);
    }

    private static AppointmentDto MapToDto(Appointment a, User customer, User provider, Domain.Entities.Service service) =>
        new(a.Id, a.CustomerId, customer.FullName, customer.Email,
            a.ProviderId, provider.FullName, a.ServiceId, service.Name,
            service.DurationMinutes, service.Price, a.StartTime, a.EndTime,
            a.Status, a.Notes, a.CancellationReason, a.CreatedAt);
}



// if i had not used the unit of work pattern, i would have had to inject multiple repositories into this handler, which would have made the code more complex and harder to maintain. By using the unit of work, i can simply inject a single instance that provides access to all the necessary repositories, making the code cleaner and more cohesive.

/***
 * // ALTERNATIVE DESIGN (Not used in your codebase)
public class BookAppointmentCommandHandler
{
    private readonly IRepository<User> _userRepo;
    private readonly IRepository<Service> _serviceRepo;
    private readonly IRepository<Appointment> _appointmentRepo;
    private readonly IRepository<AvailabilitySlot> _slotRepo;
    private readonly IUnitOfWork _unitOfWork; // Still need this for SaveChanges!

    // Constructor would be MASSIVE
    public BookAppointmentCommandHandler(
        IRepository<User> userRepo,
        IRepository<Service> serviceRepo,
        IRepository<Appointment> appointmentRepo,
        IRepository<AvailabilitySlot> slotRepo,
        IUnitOfWork unitOfWork)
    {
        // 5 parameters just for data access!
    }
}
 ***/
