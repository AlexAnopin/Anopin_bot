using Anopin.TelegramBot.Database.Context;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Anopin.TelegramBot.Database.Repositories;

public class NotificationRepository(DatabaseContext databaseContext, ILogger<INotificationRepository> logger)
    : INotificationRepository
{
    public async Task<Notification?> CreateNotification(Notification notification)
    {
        var users = notification.Users;
        var customs = notification.Elements;

        await using var transaction = await databaseContext.Database.BeginTransactionAsync();
        try
        {
            var addedNotification = new Notification()
            {
                Content = notification.Content,
                Name = notification.Name,
                Status = JobStatus.Created
            };

            var entry = await databaseContext.Notifications.AddAsync(addedNotification);
            var notificationId = entry.Entity.Id;

            foreach (var userNotification in users)
            {
                var addedUser = new UserNotification()
                {
                    NotificationId = notificationId,
                    Status = JobStatus.Created,
                    UserId = userNotification.UserId
                };

                var userEntry = await databaseContext.UserNotifications.AddAsync(addedUser);
                entry.Entity.Users.Add(userEntry.Entity);
            }

            foreach (var custom in customs)
            {
                var addedCustom = new NotificationCustomElement()
                {
                    CustomElementId = custom.CustomElementId,
                    Value = custom.Value,
                    NotificationId = notificationId
                };

                var customEntry = await databaseContext.NotificationCustomElements.AddAsync(addedCustom);
                entry.Entity.Elements.Add(customEntry.Entity);
            }

            await databaseContext.Database.CommitTransactionAsync();
            await databaseContext.SaveChangesAsync();
            return entry.Entity;
        }
        catch (Exception e)
        {
            logger.LogError(e, "Can't create notification");
            await databaseContext.Database.RollbackTransactionAsync();
            return null;
        }
    }

    public async Task<IEnumerable<Notification>> GetAsync()
    {
        var notifications = await databaseContext.Notifications.ToListAsync();
        return notifications;
    }

    public async Task<Notification?> GetAsync(long byId)
    {
        var notification = await databaseContext.Notifications.FindAsync(byId);
        if (notification == null)
            return null;


        await databaseContext.Entry(notification).Collection(x => x.Users).LoadAsync();
        await databaseContext.Entry(notification).Collection(x => x.Elements).LoadAsync();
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

    public async Task<bool> DeleteAsync(long byId)
    {
        var notification = await databaseContext.Notifications.FindAsync(byId);
        if (notification == null)
            return true;

        if (notification.Status is JobStatus.Running or JobStatus.Queued or JobStatus.Paused)
        {
            // TODO invoke bot
        }

        databaseContext.Notifications.Remove(notification);
        await databaseContext.SaveChangesAsync();
        return true;
    }
}