using AppointmentScheduler.Application.Appointments.DTOs;
using AppointmentScheduler.Application.Common.Exceptions;
using AppointmentScheduler.Application.Common.Interfaces;
using AppointmentScheduler.Domain.Enums;
using AppointmentScheduler.Domain.Interfaces;
using MediatR;

namespace AppointmentScheduler.Application.Appointments.Queries.GetAvailableSlots;

public class GetAvailableSlotsQueryHandler : IRequestHandler<GetAvailableSlotsQuery, IReadOnlyList<AvailableSlotDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICacheService _cacheService;
    private readonly IDateTimeService _dateTimeService;

    public GetAvailableSlotsQueryHandler(IUnitOfWork unitOfWork, ICacheService cacheService,
        IDateTimeService dateTimeService)
    {
        _unitOfWork = unitOfWork;
        _cacheService = cacheService;
        _dateTimeService = dateTimeService;
    }

    public async Task<IReadOnlyList<AvailableSlotDto>> Handle(GetAvailableSlotsQuery request, CancellationToken cancellationToken)
    {
        var service = await _unitOfWork.Services.GetByIdAsync(request.ServiceId, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.Service), request.ServiceId);

        if (!service.IsActive)
            throw new ConflictException("This service is currently unavailable.");

        var cacheKey = $"available-slots:{service.ProviderId}:{request.ServiceId}:{request.Date:yyyy-MM-dd}";
        var cached = await _cacheService.GetAsync<List<AvailableSlotDto>>(cacheKey, cancellationToken);
        if (cached != null)
            return cached.AsReadOnly();

        var provider = await _unitOfWork.Users.GetByIdAsync(service.ProviderId, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.User), service.ProviderId);

        var dayOfWeek = request.Date.DayOfWeek;
        var availabilitySlots = await _unitOfWork.AvailabilitySlots.FindAsync(
            s => s.ProviderId == service.ProviderId && s.DayOfWeek == dayOfWeek && s.IsActive,
            cancellationToken);

        var existingAppointments = await _unitOfWork.Appointments.FindAsync(a =>
            a.ProviderId == service.ProviderId &&
            a.Status != AppointmentStatus.Cancelled &&
            a.StartTime.Date == request.Date.ToDateTime(TimeOnly.MinValue).Date,
            cancellationToken);

        var result = new List<AvailableSlotDto>();
        var now = _dateTimeService.UtcNow;

        foreach (var slot in availabilitySlots)
        {
            var current = request.Date.ToDateTime(slot.StartTime);
            var slotEnd = request.Date.ToDateTime(slot.EndTime);

            while (current.AddMinutes(service.DurationMinutes) <= slotEnd)
            {
                var candidateEnd = current.AddMinutes(service.DurationMinutes);

                if (current > now)
                {
                    var hasConflict = existingAppointments.Any(a =>
                        a.StartTime < candidateEnd && a.EndTime > current);

                    if (!hasConflict)
                    {
                        result.Add(new AvailableSlotDto(current, candidateEnd, provider.Id, provider.FullName));
                    }
                }

                current = current.AddMinutes(slot.SlotDurationMinutes);
            }
        }

        await _cacheService.SetAsync(cacheKey, result, TimeSpan.FromMinutes(5), cancellationToken);
        return result.AsReadOnly();
    }
}
