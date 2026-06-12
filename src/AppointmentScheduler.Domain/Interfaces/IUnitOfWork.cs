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



// workflow 

/***
 * ┌─────────────────────────────────────────────────────────────────────────────┐
│                              DATABASE (PostgreSQL)                          │
│  ┌─────────┐ ┌─────────┐ ┌─────────┐ ┌─────────┐ ┌─────────┐              │
│  │ Users   │ │ Services│ │Appoint- │ │  Slots  │ │   ...   │              │
│  │ Table   │ │ Table   │ │ments    │ │  Table  │ │         │              │
│  └─────────┘ └─────────┘ └─────────┘ └─────────┘ └─────────┘              │
└─────────────────────────────────────────────────────────────────────────────┘
                                      ↑
                                      │ (EF Core maps to .NET objects)
                                      │
┌─────────────────────────────────────────────────────────────────────────────┐
│                           AppDbContext                                      │
│  "I represent the database. I hold DbSets and track changes."              │
│                                                                             │
│  DbSet<User> Users                                                         │
│  DbSet<Service> Services                                                   │
│  DbSet<Appointment> Appointments                                           │
│  DbSet<AvailabilitySlot> AvailabilitySlots                                 │
└─────────────────────────────────────────────────────────────────────────────┘
                                      ↑
                                      │ (Uses)
                                      │
┌─────────────────────────────────────────────────────────────────────────────┐
│                         GenericRepository<T>                                │
│  "I provide CRUD operations for ONE entity type."                          │
│                                                                             │
│  GetByIdAsync(), GetAllAsync(), FindAsync(), AddAsync(), etc.              │
└─────────────────────────────────────────────────────────────────────────────┘
                                      ↑
                                      │ (Wraps)
                                      │
┌─────────────────────────────────────────────────────────────────────────────┐
│                              UnitOfWork                                     │
│  "I provide access to ALL repositories + SaveChangesAsync."                │
│                                                                             │
│  Users { get; }          → GenericRepository<User>                         │
│  Services { get; }       → GenericRepository<Service>                      │
│  Appointments { get; }   → GenericRepository<Appointment>                  │
│  AvailabilitySlots { get;} → GenericRepository<AvailabilitySlot>           │
│                                                                             │
│  SaveChangesAsync()      → Calls _context.SaveChangesAsync()               │
└─────────────────────────────────────────────────────────────────────────────┘
                                      ↑
                                      │ (Injected into)
                                      │
┌─────────────────────────────────────────────────────────────────────────────┐
│                           Your Handlers                                     │
│  "I contain business logic using repositories."                            │
│                                                                             │
│  _unitOfWork.Users.GetByIdAsync(...)                                       │
│  _unitOfWork.Appointments.AddAsync(...)                                    │
│  await _unitOfWork.SaveChangesAsync()                                      │
└─────────────────────────────────────────────────────────────────────────────┘
 */