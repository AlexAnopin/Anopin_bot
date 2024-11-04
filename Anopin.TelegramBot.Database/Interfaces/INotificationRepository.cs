using Anopin.TelegramBot.Database.Models;

namespace Anopin.TelegramBot.Database.Interfaces;

public interface INotificationRepository : IRepository<Notification>
{
    Task<Notification?> CreateNotification(Notification notification);
}