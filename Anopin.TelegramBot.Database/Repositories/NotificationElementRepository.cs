using Anopin.TelegramBot.Database.Context;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;

namespace Anopin.TelegramBot.Database.Repositories;

internal sealed class NotificationElementRepository(DatabaseContext context)
    : RepositoryBase<NotificationElement>(context), INotificationElementRepository;