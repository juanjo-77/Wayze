using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using Microsoft.Extensions.DependencyInjection;
using AvanceWayze.Repositories;

namespace AvanceWayze.Services;

public class PushNotificationService : IPushNotificationService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<PushNotificationService> _logger;

    public PushNotificationService(
        IServiceScopeFactory scopeFactory,
        ILogger<PushNotificationService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;

        if (FirebaseApp.DefaultInstance == null)
        {
            try
            {
                FirebaseApp.Create(new AppOptions
                {
                    Credential = GoogleCredential.FromFile("firebase-credentials.json")
                });
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Firebase not configured: {Message}", ex.Message);
            }
        }
    }

    public async Task SendNotificationAsync(string token, string title, string body)
    {
        if (FirebaseApp.DefaultInstance == null) return;

        try
        {
            var message = new Message
            {
                Token = token,
                Notification = new Notification
                {
                    Title = title,
                    Body = body
                }
            };

            var response = await FirebaseMessaging.DefaultInstance.SendAsync(message);
            _logger.LogInformation("Push sent: {Response}", response);
        }
        catch (Exception ex)
        {
            _logger.LogError("Push failed: {Message}", ex.Message);
        }
    }

    public async Task ProcessPendingNotificationsAsync()
    {
        using var scope = _scopeFactory.CreateScope();
        var eventRepo = scope.ServiceProvider.GetRequiredService<IEventRepository>();

        var pendingEvents = await eventRepo.GetPendingNotificationsAsync();
        var now = DateTime.UtcNow;

        foreach (var evt in pendingEvents)
        {
            var notificationTime = evt.EventDate.AddMinutes(-evt.NotifyMinutesBefore);
            if (notificationTime <= now)
            {
                var user = evt.User;
                if (!string.IsNullOrEmpty(user.FirebaseToken))
                {
                    var weatherMessage = string.Empty;

                    if (evt.Latitude.HasValue && evt.Longitude.HasValue)
                    {
                        weatherMessage = "\nRevisa el clima antes de salir.";
                    }

                    var title = $"{evt.Title}";
                    var body = $"Tienes un evento pendiente: {evt.Title}{weatherMessage}";

                    await SendNotificationAsync(user.FirebaseToken, title, body);
                }

                var notif = evt.Notifications.FirstOrDefault();
                if (notif != null)
                {
                    await eventRepo.MarkNotificationSentAsync(notif.Id);
                }
            }
        }
    }
}
