using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Anopin.TelegramBot.UseCases.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Anopin.TelegramBot.UseCases.Services;

public class UserService(IUserRepository userRepository) : IUserService
{
    public async Task<DbUser> GetOrCreateUserFromTgUser(DbUser user, CancellationToken cancellationToken = default)
    {
        var existing =
            await userRepository.GetByMessengerAsync(user.MessengerPlatform, user.MessengerChatId,
                cancellationToken);
        if (existing != null)
            return existing;

        return await userRepository.AddAsync(new DbUser
        {
            MessengerPlatform = user.MessengerPlatform,
            MessengerChatId = user.MessengerChatId,
            Username = user.Username,
            Firstname = user.Firstname,
            Lastname = user.Lastname
        }, cancellationToken);
    }

    public async Task<DbUser?> FindUser(string nameOrId, CancellationToken cancellationToken = default)
    {
        if (long.TryParse(nameOrId, out var id))
            return await userRepository.GetAsync(id, cancellationToken);

        return await userRepository.Query()
            .FirstOrDefaultAsync(
                x => x.Username != null && x.Username.Equals(nameOrId),
                cancellationToken);
    }
}
