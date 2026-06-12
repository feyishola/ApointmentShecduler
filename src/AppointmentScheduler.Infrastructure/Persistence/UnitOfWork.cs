using AppointmentScheduler.Domain.Entities;
using AppointmentScheduler.Domain.Interfaces;
using AppointmentScheduler.Infrastructure.Persistence.Repositories;

namespace AppointmentScheduler.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public IRepository<User> Users { get; } // This property exposes a repository for the User entity, allowing for CRUD operations on users in the database.
    public IRepository<Service> Services { get; }
    public IRepository<Appointment> Appointments { get; }
    public IRepository<AvailabilitySlot> AvailabilitySlots { get; }

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        // Initialize repositories.  Creating the repositories and assigning to properties
        Users = new GenericRepository<User>(context);
        Services = new GenericRepository<Service>(context);
        Appointments = new GenericRepository<Appointment>(context);
        AvailabilitySlots = new GenericRepository<AvailabilitySlot>(context);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => await _context.SaveChangesAsync(cancellationToken);

    public void Dispose() => _context.Dispose();
}


// IUnitOfWork is an interface that defines a contract for a unit of work pattern, which is a design pattern used to group multiple operations together in a single transaction. The UnitOfWork class implements this interface and provides concrete implementations for the repositories and the SaveChangesAsync method. By using a unit of work, we can ensure that all operations within a transaction either succeed or fail together, maintaining data integrity and consistency.