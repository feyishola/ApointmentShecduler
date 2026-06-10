namespace AppointmentScheduler.Application.Common.Interfaces;

public interface IDateTimeService
{
    DateTime UtcNow { get; }
}
