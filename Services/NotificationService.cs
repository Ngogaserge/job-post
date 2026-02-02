using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using JobMatchingPlatform.API.Configuration;

namespace JobMatchingPlatform.API.Services;

/// <summary>
/// Service for sending email notifications to applicants
/// Uses MailKit for SMTP email delivery
/// </summary>
public class NotificationService : INotificationService
{
    private readonly EmailSettings _emailSettings;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(IConfiguration configuration, ILogger<NotificationService> logger)
    {
        _emailSettings = configuration.GetSection("EmailSettings").Get<EmailSettings>() ?? new EmailSettings();
        _logger = logger;
    }

    /// <summary>
    /// Sends an email notification when an application is received
    /// </summary>
    public async Task SendApplicationReceivedEmailAsync(string email, string firstName, string jobTitle)
    {
        if (string.IsNullOrEmpty(_emailSettings.SmtpServer))
        {
            _logger.LogWarning("Email settings not configured. Skipping email notification.");
            return;
        }

        try
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_emailSettings.FromName, _emailSettings.FromAddress));
            message.To.Add(new MailboxAddress(firstName, email));
            message.Subject = $"Application Received - {jobTitle}";

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = $@"
                    <html>
                    <body>
                        <h2>Application Received</h2>
                        <p>Dear {firstName},</p>
                        <p>Thank you for applying to the position: <strong>{jobTitle}</strong></p>
                        <p>We have received your application and our team will review it shortly.</p>
                        <p>You will be notified once there is an update on your application status.</p>
                        <br/>
                        <p>Best regards,<br/>Job Matching Platform Team</p>
                    </body>
                    </html>"
            };

            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();
            await client.ConnectAsync(_emailSettings.SmtpServer, _emailSettings.SmtpPort, SecureSocketOptions.StartTls);
            
            if (!string.IsNullOrEmpty(_emailSettings.SmtpUsername))
            {
                await client.AuthenticateAsync(_emailSettings.SmtpUsername, _emailSettings.SmtpPassword);
            }

            await client.SendAsync(message);
            await client.DisconnectAsync(true);

            _logger.LogInformation($"Application received email sent to {email}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Failed to send application received email to {email}");
            throw;
        }
    }

    /// <summary>
    /// Sends an email notification when application status is updated
    /// </summary>
    public async Task SendApplicationStatusUpdateEmailAsync(string email, string firstName, string jobTitle, string status)
    {
        if (string.IsNullOrEmpty(_emailSettings.SmtpServer))
        {
            _logger.LogWarning("Email settings not configured. Skipping email notification.");
            return;
        }

        try
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_emailSettings.FromName, _emailSettings.FromAddress));
            message.To.Add(new MailboxAddress(firstName, email));
            message.Subject = $"Application Status Update - {jobTitle}";

            var statusMessage = status switch
            {
                "UnderReview" => "is currently under review",
                "Shortlisted" => "has been shortlisted",
                "Rejected" => "has been rejected",
                "Accepted" => "has been accepted! Congratulations!",
                _ => "status has been updated"
            };

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = $@"
                    <html>
                    <body>
                        <h2>Application Status Update</h2>
                        <p>Dear {firstName},</p>
                        <p>Your application for the position: <strong>{jobTitle}</strong> {statusMessage}.</p>
                        <p>Please log in to your account to view more details.</p>
                        <br/>
                        <p>Best regards,<br/>Job Matching Platform Team</p>
                    </body>
                    </html>"
            };

            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();
            await client.ConnectAsync(_emailSettings.SmtpServer, _emailSettings.SmtpPort, SecureSocketOptions.StartTls);
            
            if (!string.IsNullOrEmpty(_emailSettings.SmtpUsername))
            {
                await client.AuthenticateAsync(_emailSettings.SmtpUsername, _emailSettings.SmtpPassword);
            }

            await client.SendAsync(message);
            await client.DisconnectAsync(true);

            _logger.LogInformation($"Application status update email sent to {email}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Failed to send application status update email to {email}");
            throw;
        }
    }
}

