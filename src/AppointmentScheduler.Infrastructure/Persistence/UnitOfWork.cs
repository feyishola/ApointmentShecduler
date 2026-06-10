using AppointmentScheduler.Domain.Entities;
using AppointmentScheduler.Domain.Interfaces;
using AppointmentScheduler.Infrastructure.Persistence.Repositories;

namespace AppointmentScheduler.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public IRepository<User> Users { get; }
    public IRepository<Service> Services { get; }
    public IRepository<Appointment> Appointments { get; }
    public IRepository<AvailabilitySlot> AvailabilitySlots { get; }

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Users = new GenericRepository<User>(context);
        Services = new GenericRepository<Service>(context);
        Appointments = new GenericRepository<Appointment>(context);
        AvailabilitySlots = new GenericRepository<AvailabilitySlot>(context);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => await _context.SaveChangesAsync(cancellationToken);

    public void Dispose() => _context.Dispose();
}
