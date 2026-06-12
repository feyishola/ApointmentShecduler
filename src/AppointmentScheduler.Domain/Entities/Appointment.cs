using AppointmentScheduler.Domain.Enums;

namespace AppointmentScheduler.Domain.Entities;

public class Appointment : BaseEntity
{
    public Guid CustomerId { get; set; }
    public User Customer { get; set; } = null!;

    public Guid ProviderId { get; set; }
    public User Provider { get; set; } = null!;

    public Guid ServiceId { get; set; }
    public Service Service { get; set; } = null!;

    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Confirmed;
    public string? Notes { get; set; }
    public string? CancellationReason { get; set; }
    public DateTime? CancelledAt { get; set; }
    public string? ReminderJobId { get; set; }
}


// Note that the Appointment class represents an appointment entity in the domain model. It includes properties for the customer, provider, service, start and end times, status, notes, cancellation reason, and reminder job ID. The class inherits from BaseEntity, which likely includes common properties such as Id and timestamps. This structure allows us to manage appointments effectively within our application, ensuring that we can track all relevant information related to each appointment.
// This class is free of any data annotations (such as [Key], [Required], [MaxLength]), which means that the configuration for how this entity maps to the database will be handled separately, likely in a configuration class using Entity Framework Core's Fluent API. This approach promotes separation of concerns and keeps the entity class clean and focused on representing the domain model.
// Why not use Data Annotations? Domain layer should be clean - no database concerns. Using Fluent API for configuration allows for more complex and flexible configurations that may not be easily achievable with data annotations. It also keeps the entity classes cleaner and more focused on the domain model, while the configuration classes handle all the database mapping details. This separation can make it easier to maintain and evolve the data model over time, especially as the application grows in complexity.
// The configuration for this entity will be defined in the AppointmentConfiguration class, where we will specify the primary key, required properties, relationships, and any constraints or indexes needed to optimize database performance. This allows us to maintain a clear separation between our domain model and the database schema, making our code more maintainable and flexible as our application evolves.