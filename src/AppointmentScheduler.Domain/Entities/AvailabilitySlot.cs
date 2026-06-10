namespace AppointmentScheduler.Domain.Entities;

public class AvailabilitySlot : BaseEntity
{
    public Guid ProviderId { get; set; }
    public User Provider { get; set; } = null!;

    public DayOfWeek DayOfWeek { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public bool IsActive { get; set; } = true;

    public int SlotDurationMinutes { get; set; } = 60;
}
