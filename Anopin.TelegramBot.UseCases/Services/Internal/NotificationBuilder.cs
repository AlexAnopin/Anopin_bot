using Anopin.TelegramBot.Database.Models;
using Anopin.TelegramBot.Database.Transactions;
using Anopin.TelegramBot.UseCases.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace Anopin.TelegramBot.UseCases.Services.Internal;

internal sealed class NotificationBuilder(
    string notificationName,
    NotificationType type,
    ITransactionRepository transactionRepository,
    INotificationServiceInternal notificationService,
    ILogger<INotificationBuilder> logger
) : INotificationBuilder
{
    private readonly HashSet<long> _users = new HashSet<long>();
    private readonly List<ElementInlineButton> _elementsValues = new List<ElementInlineButton>();
    private IContentBuilder _contentBuilder = CreateContentBuilder(type);

    public INotificationBuilder AddUser(long userId)
    {
        _users.Add(userId);
        return this;
    }

    public INotificationBuilder AddInlineButton(string text, string callbackDataOrUrl)
    {
        var element = new ElementInlineButton(text, callbackDataOrUrl);
        _elementsValues.Add(element);
        return this;
    }

    public INotificationBuilder SetName(string name)
    {
        notificationName = name;
        return this;
    }

    public INotificationBuilder SetType(NotificationType notificationType)
    {
        _contentBuilder = CreateContentBuilder(notificationType);
        return this;
    }

    public IContentBuilder ContentBuilder() => _contentBuilder;

    public bool IsValid()
    {
        var content = _contentBuilder.Build();
        if (string.IsNullOrEmpty(content))
            return false;

        if (_users.Count == 0)
            return false;

        if (string.IsNullOrEmpty(notificationName))
            return false;

        return true;
    }

    public Notification Build()
    {
        throw new NotImplementedException();
    }


    public async Task<Notification?> CreateAsync(CancellationToken cancellationToken)
    {
        if (IsValid() == false)
            throw new InvalidOperationException("Notification is not configured yet.");

        await using var transaction = await transactionRepository.BeginTransactionAsync(cancellationToken);
        try
        {
            var addEntry = new Notification()
            {
                Name = notificationName,
                Status = JobStatus.Created,
                NotificationType = _contentBuilder.GetNotificationType()
            };


            var notification = await notificationService.CreateNotification(addEntry, cancellationToken);

            var userNotifications = _users.Select(x => new UserNotification()
            {
                NotificationId = notification.Id,
                Status = JobStatus.Created,
                UserId = x
            }).ToList();

            await notificationService.AddUsers(userNotifications, cancellationToken);
            notification.Users = userNotifications;

            var elements = _elementsValues.Select(x => new NotificationElement()
            {
                NotificationId = notification.Id,
                Value = x.GetValue()
            }).ToList();

            if (elements.Count > 0)
            {
                await notificationService.AddElements(elements, cancellationToken);
                notification.Elements = elements;
            }
            else
            {
                notification.Elements = Array.Empty<NotificationElement>();
            }

            var content = new NotificationContent()
            {
                NotificationId = notification.Id,
                Content = _contentBuilder.Build()
            };
            await notificationService.AddContent(content, cancellationToken);
            notification.Content = content;
            await transactionRepository.SaveDatabaseAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return notification;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error when created notification.");
            await transaction.RollbackAsync(cancellationToken);
            return null;
        }
    }


    private static IContentBuilder CreateContentBuilder(NotificationType notificationType)
    {
        return notificationType switch
        {
            NotificationType.Text => new TextContentBuilder(),
            NotificationType.Image or NotificationType.Video or NotificationType.Document => new FileContentBuilder(
                notificationType),
            _ => throw new ArgumentOutOfRangeException(nameof(notificationType),
                "No one content builder for specified type.")
        };
    }
}