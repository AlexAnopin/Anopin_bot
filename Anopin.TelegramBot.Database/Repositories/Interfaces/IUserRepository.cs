using Anopin.TelegramBot.Database.Models;

namespace Anopin.TelegramBot.Database.Interfaces;

public interface IUserRepository : IRepository<DbUser>
{
    Task<DbUser?> GetByMessengerAsync(MessengerPlatform platform, long messengerChatId,
        CancellationToken cancellationToken = default);
}
