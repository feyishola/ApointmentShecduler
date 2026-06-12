using AppointmentScheduler.Application.Common.Interfaces;
using AppointmentScheduler.Domain.Enums;
using AppointmentScheduler.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace AppointmentScheduler.Infrastructure.BackgroundJobs;

public class AppointmentReminderJob
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailService _emailService;
    private readonly ILogger<AppointmentReminderJob> _logger;

    public AppointmentReminderJob(IUnitOfWork unitOfWork, IEmailService emailService,
        ILogger<AppointmentReminderJob> logger)
    {
        _unitOfWork = unitOfWork;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task SendReminderAsync(Guid appointmentId)
    {
        var appointment = await _unitOfWork.Appointments.GetByIdAsync(appointmentId);
        if (appointment is null || appointment.Status != AppointmentStatus.Confirmed)
        {
            _logger.LogInformation("Reminder skipped for appointment {Id} — not found or not confirmed.", appointmentId);
            return;
        }

        var customer = await _unitOfWork.Users.GetByIdAsync(appointment.CustomerId);
        var provider = await _unitOfWork.Users.GetByIdAsync(appointment.ProviderId);
        var service = await _unitOfWork.Services.GetByIdAsync(appointment.ServiceId);

        if (customer == null || provider == null || service == null) return;

        await _emailService.SendAppointmentReminderAsync(
            customer.Email, customer.FullName, service.Name,
            provider.FullName, appointment.StartTime);

        _logger.LogInformation("Reminder sent for appointment {Id}", appointmentId);
    }

    public async Task ProcessUpcomingRemindersAsync()
    // Processes all upcoming appointment reminders within the specified time window.
    {
        var reminderWindow = DateTime.UtcNow.AddHours(24);
        var notifyAfter = DateTime.UtcNow.AddHours(23);

        var upcoming = await _unitOfWork.Appointments.FindAsync(a =>
            a.Status == AppointmentStatus.Confirmed &&
            a.StartTime >= notifyAfter &&
            a.StartTime <= reminderWindow &&
            a.ReminderJobId == null);

        _logger.LogInformation("Processing {Count} upcoming appointment reminders", upcoming.Count);

        foreach (var appointment in upcoming)
        {
            await SendReminderAsync(appointment.Id);
        }
    }
}
