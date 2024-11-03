using Anopin.TelegramBot.Database.Models;
using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Types.Enums;

namespace Anopin.TelegramBot.Bot.Services;

public class BotNotification(ITelegramBotClient botClient, ILogger<IBotNotification> logger) : IBotNotification
{
    public async Task<JobStatus> SendNotification(DbUser user, Notification notification)
    {
        var content = notification.Content;
        var userId = user.Id;


        var message = await botClient.SendTextMessageAsync(userId, content, parseMode: ParseMode.Html);
        logger.LogInformation("Message was send: {id}, {date}", message.MessageId, message.Date);

        return JobStatus.Completed;
    }
}