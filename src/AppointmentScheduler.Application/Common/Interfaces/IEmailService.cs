namespace AppointmentScheduler.Application.Common.Interfaces;

public interface IEmailService
{
    Task SendAppointmentConfirmationAsync(string toEmail, string toName, string serviceName,
        string providerName, DateTime appointmentTime, CancellationToken cancellationToken = default);

    Task SendAppointmentCancellationAsync(string toEmail, string toName, string serviceName,
        DateTime appointmentTime, string? reason, CancellationToken cancellationToken = default);

    Task SendAppointmentReminderAsync(string toEmail, string toName, string serviceName,
        string providerName, DateTime appointmentTime, CancellationToken cancellationToken = default);
}
