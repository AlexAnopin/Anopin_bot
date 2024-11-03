using Anopin.TelegramBot.Database.Models;

namespace Anopin.TelegramBot.Bot.Services;

public interface IBotNotification
{
    Task<JobStatus> SendNotification(DbUser user, Notification notification);
}