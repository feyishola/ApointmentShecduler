using AppointmentScheduler.Application.Common.Interfaces;
using AppointmentScheduler.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AppointmentScheduler.Infrastructure.Persistence;

public class AppDbContext : DbContext, IApplicationDbContext
{
    // The constructor takes DbContextOptions and passes them to the base DbContext class. This allows us to configure our database connection and other options from outside the context, typically in the startup configuration of our application. By using dependency injection to provide the options, we can easily switch between different database providers or configurations without changing the context code itself.
    // the base(options) call is necessary to ensure that the DbContext is properly initialized with the provided options, which include things like the connection string and any other configuration settings needed to connect to the database. This is a standard pattern when working with Entity Framework Core, allowing for flexibility and separation of concerns in how we configure our data access layer. its like inheriting the constructor of the base class (DbContext) and passing the options to it, so that the DbContext can use those options to set up the database connection and other configurations when it is instantiated.
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

// These DbSet properties represent the tables in our database. Each DbSet corresponds to a specific entity type (User, Service, Appointment, AvailabilitySlot) and allows us to perform CRUD operations on those entities through Entity Framework Core's LINQ queries and change tracking features.
    public DbSet<User> Users => Set<User>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<AvailabilitySlot> AvailabilitySlots => Set<AvailabilitySlot>();

// The OnModelCreating method is overridden to apply any entity configurations defined in the same assembly. This allows us to keep our entity configurations organized and separate from the context itself. By calling ApplyConfigurationsFromAssembly, we can automatically apply all configurations that implement IEntityTypeConfiguration<T> without having to register each one manually. This promotes a clean separation of concerns and makes it easier to maintain our entity configurations as the application grows. The older approach of manually applying configurations (e.g., modelBuilder.ApplyConfiguration(new UserConfiguration())) is more verbose and less scalable, especially as the number of entities increases.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}


// AppDbContext is the main database context class that inherits from Entity Framework Core's DbContext. It defines DbSet properties for each of the main entities in our application (User, Service, Appointment, AvailabilitySlot), which represent the tables in our database. The OnModelCreating method is overridden to apply any entity configurations defined in the same assembly, allowing us to keep our entity configurations organized and separate from the context itself. By implementing IApplicationDbContext, we can abstract away the details of our data access layer and make it easier to test and maintain our application.