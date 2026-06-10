using AppointmentScheduler.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace AppointmentScheduler.Infrastructure.Services;

public class MockEmailService : IEmailService
{
    private readonly ILogger<MockEmailService> _logger;

    public MockEmailService(ILogger<MockEmailService> logger)
    {
        _logger = logger;
    }

    public Task SendAppointmentConfirmationAsync(string toEmail, string toName, string serviceName,
        string providerName, DateTime appointmentTime, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "[EMAIL MOCK] Confirmation → {ToEmail} | Service: {ServiceName} with {ProviderName} at {Time:yyyy-MM-dd HH:mm} UTC",
            toEmail, serviceName, providerName, appointmentTime);
        return Task.CompletedTask;
    }

    public Task SendAppointmentCancellationAsync(string toEmail, string toName, string serviceName,
        DateTime appointmentTime, string? reason, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "[EMAIL MOCK] Cancellation → {ToEmail} | Service: {ServiceName} at {Time:yyyy-MM-dd HH:mm} UTC | Reason: {Reason}",
            toEmail, serviceName, appointmentTime, reason ?? "Not specified");
        return Task.CompletedTask;
    }

    public Task SendAppointmentReminderAsync(string toEmail, string toName, string serviceName,
        string providerName, DateTime appointmentTime, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "[EMAIL MOCK] Reminder → {ToEmail} | Service: {ServiceName} with {ProviderName} at {Time:yyyy-MM-dd HH:mm} UTC",
            toEmail, serviceName, providerName, appointmentTime);
        return Task.CompletedTask;
    }
}
