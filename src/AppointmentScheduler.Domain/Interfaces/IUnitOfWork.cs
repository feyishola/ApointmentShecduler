using AppointmentScheduler.Domain.Entities;

namespace AppointmentScheduler.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IRepository<User> Users { get; }
    IRepository<Service> Services { get; }
    IRepository<Appointment> Appointments { get; }
    IRepository<AvailabilitySlot> AvailabilitySlots { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
