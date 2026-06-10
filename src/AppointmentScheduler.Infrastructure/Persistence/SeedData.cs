using AppointmentScheduler.Domain.Entities;
using AppointmentScheduler.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AppointmentScheduler.Infrastructure.Persistence;

public static class SeedData
{
    public static async Task SeedAsync(AppDbContext context, ILogger logger)
    {
        await context.Database.MigrateAsync();

        if (await context.Users.AnyAsync()) return;

        logger.LogInformation("Seeding initial data...");

        var adminId = Guid.NewGuid();
        var providerId = Guid.NewGuid();
        var customerId = Guid.NewGuid();

        var users = new List<User>
        {
            new()
            {
                Id = adminId,
                FirstName = "Admin",
                LastName = "User",
                Email = "admin@appointmentscheduler.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                Role = UserRole.Admin
            },
            new()
            {
                Id = providerId,
                FirstName = "Jane",
                LastName = "Smith",
                Email = "provider@appointmentscheduler.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Provider123!"),
                Role = UserRole.Provider,
                PhoneNumber = "+1-555-0100"
            },
            new()
            {
                Id = customerId,
                FirstName = "John",
                LastName = "Doe",
                Email = "customer@appointmentscheduler.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Customer123!"),
                Role = UserRole.Customer,
                PhoneNumber = "+1-555-0200"
            }
        };

        await context.Users.AddRangeAsync(users);

        var services = new List<Service>
        {
            new()
            {
                Name = "Haircut",
                Description = "Classic haircut with wash and style",
                DurationMinutes = 45,
                Price = 35.00m,
                ProviderId = providerId
            },
            new()
            {
                Name = "Swedish Massage",
                Description = "Relaxing 60-minute full body massage",
                DurationMinutes = 60,
                Price = 85.00m,
                ProviderId = providerId
            },
            new()
            {
                Name = "Deep Tissue Massage",
                Description = "Therapeutic 90-minute deep tissue massage",
                DurationMinutes = 90,
                Price = 120.00m,
                ProviderId = providerId
            },
            new()
            {
                Name = "Facial",
                Description = "Classic facial treatment",
                DurationMinutes = 60,
                Price = 65.00m,
                ProviderId = providerId
            }
        };

        await context.Services.AddRangeAsync(services);

        var availability = new List<AvailabilitySlot>
        {
            new() { ProviderId = providerId, DayOfWeek = DayOfWeek.Monday, StartTime = new TimeOnly(9, 0), EndTime = new TimeOnly(17, 0), SlotDurationMinutes = 60 },
            new() { ProviderId = providerId, DayOfWeek = DayOfWeek.Tuesday, StartTime = new TimeOnly(9, 0), EndTime = new TimeOnly(17, 0), SlotDurationMinutes = 60 },
            new() { ProviderId = providerId, DayOfWeek = DayOfWeek.Wednesday, StartTime = new TimeOnly(9, 0), EndTime = new TimeOnly(17, 0), SlotDurationMinutes = 60 },
            new() { ProviderId = providerId, DayOfWeek = DayOfWeek.Thursday, StartTime = new TimeOnly(9, 0), EndTime = new TimeOnly(17, 0), SlotDurationMinutes = 60 },
            new() { ProviderId = providerId, DayOfWeek = DayOfWeek.Friday, StartTime = new TimeOnly(9, 0), EndTime = new TimeOnly(15, 0), SlotDurationMinutes = 60 }
        };

        await context.AvailabilitySlots.AddRangeAsync(availability);
        await context.SaveChangesAsync();

        logger.LogInformation("Seed data applied successfully.");
    }
}
