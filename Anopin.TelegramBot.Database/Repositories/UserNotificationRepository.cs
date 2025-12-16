using Anopin.TelegramBot.Database.Context;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;

namespace Anopin.TelegramBot.Database.Repositories;

internal sealed class UserNotificationRepository(DatabaseContext context) :
    RepositoryBase<UserNotification>(context),
    IUserNotificationRepository
{
}