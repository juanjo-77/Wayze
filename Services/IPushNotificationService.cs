namespace AvanceWayze.Services;

public interface IPushNotificationService
{
    Task SendNotificationAsync(string token, string title, string body);
    Task ProcessPendingNotificationsAsync();
}
