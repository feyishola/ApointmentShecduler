using AppointmentScheduler.Application.Availability.DTOs;
using AppointmentScheduler.Application.Common.Exceptions;
using AppointmentScheduler.Application.Common.Interfaces;
using AppointmentScheduler.Domain.Entities;
using AppointmentScheduler.Domain.Enums;
using AppointmentScheduler.Domain.Interfaces;
using MediatR;

namespace AppointmentScheduler.Application.Availability.Commands.CreateAvailabilitySlot;

public class CreateAvailabilitySlotCommandHandler : IRequestHandler<CreateAvailabilitySlotCommand, AvailabilitySlotDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;

    public CreateAvailabilitySlotCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser)
    {
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<AvailabilitySlotDto> Handle(CreateAvailabilitySlotCommand request, CancellationToken cancellationToken)
    {
        var providerId = _currentUser.UserId ?? throw new ForbiddenAccessException();

        var provider = await _unitOfWork.Users.GetByIdAsync(providerId, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.User), providerId);

        if (provider.Role != UserRole.Provider)
            throw new ForbiddenAccessException("Only providers can set availability.");

        var slot = new AvailabilitySlot
        {
            ProviderId = providerId,
            DayOfWeek = request.DayOfWeek,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            SlotDurationMinutes = request.SlotDurationMinutes
        };

        await _unitOfWork.AvailabilitySlots.AddAsync(slot, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new AvailabilitySlotDto(slot.Id, slot.ProviderId, provider.FullName,
            slot.DayOfWeek, slot.StartTime, slot.EndTime, slot.SlotDurationMinutes, slot.IsActive);
    }
}
