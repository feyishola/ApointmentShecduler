using FluentValidation;

namespace AppointmentScheduler.Application.Availability.Commands.CreateAvailabilitySlot;

public class CreateAvailabilitySlotCommandValidator : AbstractValidator<CreateAvailabilitySlotCommand>
{
    public CreateAvailabilitySlotCommandValidator()
    {
        RuleFor(x => x.DayOfWeek).IsInEnum();
        RuleFor(x => x.SlotDurationMinutes).GreaterThan(0).LessThanOrEqualTo(480);
        RuleFor(x => x).Must(x => x.EndTime > x.StartTime)
            .WithMessage("EndTime must be after StartTime.");
    }
}
