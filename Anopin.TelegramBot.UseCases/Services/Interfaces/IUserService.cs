using Anopin.TelegramBot.Database.Models;

namespace Anopin.TelegramBot.UseCases.Services.Interfaces;

public interface IUserService
{
    Task<DbUser> GetOrCreateUserFromTgUser(DbUser user, CancellationToken cancellationToken = default);
    Task<DbUser?> FindUser(string nameOrId, CancellationToken cancellationToken = default);
}