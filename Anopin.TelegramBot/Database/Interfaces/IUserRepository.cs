using Anopin.TelegramBot.Database.Models;
using Telegram.Bot.Types;

namespace Anopin.TelegramBot.Database.Interfaces;

public interface IUserRepository : IRepository<DbUser, DbUser>
{
    Task<DbUser> GetOrCreateUserFromTgUser(User user);
    Task<DbUser?> FindUser(string nameOrId);
}