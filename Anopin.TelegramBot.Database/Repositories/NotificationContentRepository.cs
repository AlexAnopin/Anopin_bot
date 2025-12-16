using Anopin.TelegramBot.Database.Context;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;

namespace Anopin.TelegramBot.Database.Repositories;

public class NotificationContentRepository(DatabaseContext context)
    : RepositoryBase<NotificationContent>(context), INotificationContentRepository;