using Anopin.TelegramBot.Database.Context;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Microsoft.EntityFrameworkCore;

namespace Anopin.TelegramBot.Database.Repositories;

public class NotificationRepository(DatabaseContext databaseContext) : INotificationRepository
{
    public async Task<IEnumerable<Notification>> GetAsync()
    {
        var notifications = await databaseContext.Notifications.ToListAsync();
        return notifications;
    }

    public async Task<Notification?> GetAsync(long byId)
    {
        var notification = await databaseContext.Notifications.FindAsync(byId);
        return notification;
    }

    public async Task<Notification> AddAsync(Notification entry)
    {
        var notification = await databaseContext.Notifications.AddAsync(entry);
        await databaseContext.SaveChangesAsync();
        return notification.Entity;
    }

    public Task<Notification?> UpdateAsync(Notification entry)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteAsync(long byId)
    {
        throw new NotImplementedException();
    }
}