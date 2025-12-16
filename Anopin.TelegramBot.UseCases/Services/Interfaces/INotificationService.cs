using Anopin.TelegramBot.Database.Models;

namespace Anopin.TelegramBot.UseCases.Services.Interfaces;

public interface INotificationService
{
    INotificationBuilder CreateBuilder(string notificationName, NotificationType notificationType);
}

internal interface INotificationServiceInternal
{
    Task<Notification> CreateNotification(Notification addEntry, CancellationToken cancellationToken);
    Task AddUsers(IEnumerable<UserNotification> userNotifications, CancellationToken cancellationToken);
    Task AddElements(IEnumerable<NotificationElement> elements, CancellationToken cancellationToken);
    Task AddContent(NotificationContent content, CancellationToken cancellationToken);
}