using Anopin.TelegramBot.Database.Models;

namespace Anopin.TelegramBot.Database.Interfaces;

public interface IUserRepository : IRepository<DbUser, DbUser>
{
    Task<DbUser> GetOrCreateUserFromTgUser(DbUser user);
    Task<DbUser?> FindUser(string nameOrId);
}