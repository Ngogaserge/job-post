namespace JobMatchingPlatform.API.Services;

/// <summary>
/// Interface for notification service
/// </summary>
public interface INotificationService
{
    Task SendApplicationReceivedEmailAsync(string email, string firstName, string jobTitle);
    Task SendApplicationStatusUpdateEmailAsync(string email, string firstName, string jobTitle, string status);
}




