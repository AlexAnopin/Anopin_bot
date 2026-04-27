using Anopin.TelegramBot.Bot.Services.CustomElements;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace Anopin.TelegramBot.Bot.Services.Backgrounds;

public interface ICommandPayload
{
}

public record SendNotificationPayload(int NotificationId) : ICommandPayload;

public interface ICommandHandler<in T> where T : ICommandPayload
{
    Task HandleAsync(T command, CancellationToken cancellationToken);
}

public sealed class SendNotificationCommand(
    INotificationRepository notificationRepository,
    ITelegramBotClient botClient,
    ILogger<SendNotificationPayload> logger)
    : ICommandHandler<SendNotificationPayload>
{
    private readonly SemaphoreSlim _semaphoreSlim = new SemaphoreSlim(3);

    public async Task HandleAsync(SendNotificationPayload command, CancellationToken cancellationToken)
    {
        var notification = await notificationRepository.GetAsync(command.NotificationId, cancellationToken);
        if (notification == null)
            return;

        var content = notification.Content;
        var elements = notification.Elements;
        var users = notification.Users;

        
    }
}