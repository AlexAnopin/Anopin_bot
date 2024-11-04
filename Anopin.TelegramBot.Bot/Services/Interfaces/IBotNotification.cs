using Anopin.TelegramBot.Database.Models;

namespace Anopin.TelegramBot.Bot.Services.Interfaces;

public interface IBotNotification
{
    Task<JobStatus> SendNotification(DbUser user, Notification notification);
}