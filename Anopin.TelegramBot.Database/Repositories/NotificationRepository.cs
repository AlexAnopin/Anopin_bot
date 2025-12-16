using Anopin.TelegramBot.Database.Context;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Anopin.TelegramBot.Database.Repositories;

internal sealed class NotificationRepository(DatabaseContext databaseContext)
    : RepositoryBase<Notification>(databaseContext), INotificationRepository
{
    public override async Task<Notification?> GetAsync(long byId, CancellationToken cancellationToken)
    {
        var firstOrDefault = await Query()
            .Include(x => x.Users)
            .Include(x => x.Elements)
            .Include(x => x.Content)
            .FirstOrDefaultAsync(x => x.Id == byId, cancellationToken: cancellationToken);

        return firstOrDefault;
    }

    public override async Task<bool> DeleteAsync(long byId, CancellationToken cancellationToken)
    {
        var notification = await Find(byId, cancellationToken);
        if (notification == null)
            return true;

        if (notification.Status is JobStatus.Running or JobStatus.Queued or JobStatus.Paused)
        {
            // TODO invoke bot
        }

        await base.DeleteAsync(byId, cancellationToken);
        return true;
    }
}