using System.Linq.Expressions;
using AppointmentScheduler.Domain.Entities;
using AppointmentScheduler.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AppointmentScheduler.Infrastructure.Persistence.Repositories;

public class GenericRepository<T> : IRepository<T> where T : BaseEntity

// IRepository<T> where T : BaseEntity, where T : BaseEntity is a generic type constraint that ensures that the type parameter T must be a class that inherits from BaseEntity. This allows us to use the properties and methods defined in BaseEntity (such as Id, CreatedAt, UpdatedAt) within our GenericRepository implementation, while still allowing for flexibility to work with any entity type that extends BaseEntity. By enforcing this constraint, we can ensure that all entities managed by the GenericRepository have a consistent set of base properties and behaviors, which simplifies our data access layer and promotes code reuse across different entity types.

{
    protected readonly AppDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public GenericRepository(AppDbContext context)
    {
        _context = context; // this line initializes the _context field with the instance of AppDbContext passed into the constructor. This allows the repository to interact with the database through Entity Framework Core's DbContext, enabling it to perform CRUD operations on the entities.
        _dbSet = context.Set<T>(); // this line initializes the _dbSet field by calling the Set<T>() method on the AppDbContext instance. The Set<T>() method returns a DbSet<T> that represents the collection of entities of type T in the database. This allows the GenericRepository to perform operations such as querying, adding, updating, and deleting entities of type T using Entity Framework Core's DbSet functionality. By using a generic type parameter T, this repository can work with any entity type that inherits from BaseEntity, providing a flexible and reusable data access layer for our application.
    }

    public async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await _dbSet.FindAsync([id], cancellationToken);

    public async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _dbSet.AsNoTracking().ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
        => await _dbSet.AsNoTracking().Where(predicate).ToListAsync(cancellationToken);

    public async Task<T?> FindOneAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
        => await _dbSet.AsNoTracking().FirstOrDefaultAsync(predicate, cancellationToken);

    public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
        => await _dbSet.AddAsync(entity, cancellationToken);

    public void Update(T entity)
    {
        _dbSet.Attach(entity);
        _context.Entry(entity).State = EntityState.Modified;
    }

    public void Remove(T entity)
        => _dbSet.Remove(entity);

    public async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
        => await _dbSet.AnyAsync(predicate, cancellationToken);

    public async Task<int> CountAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
        => await _dbSet.CountAsync(predicate, cancellationToken);
}


// _dbSet Gives us access to a SPECIFIC table (e.g., Users table), allowing us to perform operations like querying, adding, updating, and deleting records for that entity type. By using _dbSet, we can leverage Entity Framework Core's powerful querying capabilities and change tracking features to manage our data effectively within the repository pattern. This abstraction allows us to keep our data access logic clean and reusable across different entity types while still providing the necessary functionality to interact with the database.
// _context Gives us access to the ENTIRE database + change tracking. It is the instance of AppDbContext that is injected into the GenericRepository through its constructor. It represents the database context and provides access to the underlying database connection, change tracking, and other features of Entity Framework Core. By using _context, we can perform operations such as saving changes to the database, managing transactions, and accessing other DbSets or services defined in the AppDbContext. This allows us to maintain a clean separation of concerns between our data access layer (the repository) and our database context, while still enabling us to leverage the full capabilities of Entity Framework Core for managing our data.
// Without _dbSet (using _context directly - more verbose) return await _context.Set<T>().FindAsync(id);  // Have to call Set<T>() every time


// _dbSet.Attach(entity);       this Uses _dbSet. Attach is used to attach an entity to the context in an unchanged state. This is necessary when we want to update an existing entity that is not currently being tracked by the context. By attaching the entity, we inform Entity Framework Core that this entity exists in the database and should be tracked for changes. After attaching, we can set the entity's state to Modified, which tells EF Core that all properties of the entity should be updated in the database when SaveChangesAsync is called. This approach allows us to update entities without having to first retrieve them from the database, which can improve performance in certain scenarios where we already have the entity data available and just need to apply updates.
//  _context.Entry(entity).State = EntityState.Modified;  this Uses _context. After attaching the entity to the context, we set its state to Modified. This tells Entity Framework Core that the entity has been changed and that all of its properties should be updated in the database when SaveChangesAsync is called. By setting the state to Modified, we ensure that EF Core generates the appropriate SQL UPDATE statement to persist the changes to the database. This approach allows us to update entities without having to first retrieve them from the database, which can improve performance in scenarios where we already have the entity data available and just need to apply updates.

// Expression<Func<T, bool>> is a description of a condition that can be converted to SQL.
// Part Func<T, bool> A function that takes T and returns true/false. For example, e => e.Name == "John" is a Func<T, bool> that checks if the Name property of an entity is equal to "John". This allows us to filter entities based on specific criteria when querying the database.
// Part Expression<...>  Wraps that function as DATA, not code. This allows Entity Framework Core to analyze the expression tree and translate it into a SQL WHERE clause when executing the query against the database. By using Expression<Func<T, bool>>, we can write flexible and reusable repository methods that can accept any condition for filtering entities without having to write specific methods for each case. This approach promotes code reuse and allows us to leverage the full power of LINQ and Entity Framework Core's querying capabilities while maintaining a clean and efficient data access layer.

/**
*  Expression<Func<T, bool>> predicate
        ↑         ↑      ↑
        │         │      └── Returns true/false (a condition)
        │         └── A function that takes T
        └── Wraps it as data (not executable code)
**/

// GenericRepository is a concrete implementation of the IRepository<T> interface, providing basic CRUD operations for any entity type that inherits from BaseEntity. It uses Entity Framework Core's DbSet to interact with the database and provides methods for retrieving, adding, updating, and deleting entities. By using a generic repository, we can avoid duplicating code for each entity type and promote code reuse across our data access layer.
// (Expression<Func<T, bool>> predicate) is a way to pass a lambda expression as a parameter to the method, allowing us to specify a condition for filtering the entities. For example, we can call FindAsync(e => e.Name == "John") to find all entities where the Name property is equal to "John". This makes our repository methods flexible and reusable for different types of queries without having to write specific methods for each case. Secondly, its not just a simple Func<T, bool>, but an Expression<Func<T, bool>>. This means that the lambda expression is not executed in memory but is instead translated into a SQL WHERE clause by Entity Framework Core. This allows for efficient querying of the database, as the filtering is done at the database level rather than retrieving all records and filtering them in memory. compared to a simple Func<T, bool>, which would require fetching all records and then applying the filter in memory, an Expression<Func<T, bool>> allows for more efficient querying by leveraging the database's capabilities.
// AsNoTracking() is used to improve performance when we only need to read data without making any modifications. It tells Entity Framework Core not to track the entities in the change tracker, which reduces memory usage and speeds up query execution. This is especially beneficial for read-only operations where we don't need to update or delete the entities, as it avoids the overhead of tracking changes and managing entity states. By using AsNoTracking(), we can optimize our queries and improve the overall performance of our application when retrieving data.
//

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