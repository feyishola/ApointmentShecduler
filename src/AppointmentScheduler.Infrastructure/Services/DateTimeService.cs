using AppointmentScheduler.Application.Common.Interfaces;

namespace AppointmentScheduler.Infrastructure.Services;

public class DateTimeService : IDateTimeService
{
    public DateTime UtcNow => DateTime.UtcNow;
}
