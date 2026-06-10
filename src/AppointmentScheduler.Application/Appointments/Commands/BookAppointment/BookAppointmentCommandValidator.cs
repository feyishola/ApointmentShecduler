using FluentValidation;

namespace AppointmentScheduler.Application.Appointments.Commands.BookAppointment;

public class BookAppointmentCommandValidator : AbstractValidator<BookAppointmentCommand>
{
    public BookAppointmentCommandValidator()
    {
        RuleFor(x => x.ServiceId).NotEmpty();
        RuleFor(x => x.StartTime).GreaterThan(DateTime.UtcNow)
            .WithMessage("Appointment must be scheduled in the future.");
        RuleFor(x => x.Notes).MaximumLength(500);
    }
}
