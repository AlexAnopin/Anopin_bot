using Anopin.TelegramBot.Bot.Factories.Interfaces;
using Anopin.TelegramBot.Bot.Services.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace Anopin.TelegramBot.Bot.Services;

public class BotNotification(
    ITelegramBotClient botClient,
    INotificationFactory notificationFactory,
    ILogger<IBotNotification> logger) : IBotNotification
{
    public async Task<JobStatus> SendNotification(DbUser user, Notification notification)
    {
        var content = notification.Content;
        var userId = user.Id;
        var reply = new InlineKeyboardMarkup();

        foreach (var customElement in notification.Elements)
        {
            var customName = customElement.CustomElement.Key;
            var builder = notificationFactory.GetElementCreator(customName);
            builder.AddElements(reply, customElement);
        }

        try
        {
            var message =
                await botClient.SendTextMessageAsync(userId, content, parseMode: ParseMode.Html, replyMarkup: reply);
            logger.LogInformation("Message was send: {id}, {date}", message.MessageId, message.Date);
            return JobStatus.Completed;
        }
        catch (ApiRequestException apiException)
        {
            logger.LogInformation(apiException, "Can't send message");
            return JobStatus.Exception;
        }
    }
}