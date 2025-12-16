using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Anopin.TelegramBot.Database.Transactions;
using Anopin.TelegramBot.UseCases.Services.Interfaces;
using Anopin.TelegramBot.UseCases.Services.Internal;
using Microsoft.Extensions.Logging;

namespace Anopin.TelegramBot.UseCases.Services;

public class NotificationService(
    ITransactionRepository transactionRepository,
    INotificationRepository notificationRepository,
    INotificationContentRepository notificationContentRepository,
    INotificationElementRepository notificationElementRepository,
    IUserNotificationRepository userNotificationRepository,
    ILoggerFactory loggerFactory
) : INotificationService, INotificationServiceInternal

{
    public INotificationBuilder CreateBuilder(string notificationName, NotificationType notificationType) =>
        new NotificationBuilder(notificationName, notificationType, transactionRepository, this,
            loggerFactory.CreateLogger<INotificationBuilder>());

    public async Task<Notification> CreateNotification(Notification addEntry, CancellationToken cancellationToken) =>
        await notificationRepository.AddAsync(addEntry, cancellationToken);

    public async Task AddUsers(IEnumerable<UserNotification> userNotifications, CancellationToken cancellationToken) =>
        await userNotificationRepository.AddRangeAsync(userNotifications, cancellationToken);

    public async Task AddElements(IEnumerable<NotificationElement> elements, CancellationToken cancellationToken) =>
        await notificationElementRepository.AddRangeAsync(elements, cancellationToken);

    public async Task AddContent(NotificationContent content, CancellationToken cancellationToken) =>
        await notificationContentRepository.AddAsync(content, cancellationToken);
}