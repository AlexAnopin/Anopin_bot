using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Anopin.TelegramBot.UseCases.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Anopin.TelegramBot.UseCases.Services;

public class UserService(IUserRepository userRepository) : IUserService
{
    public async Task<DbUser> GetOrCreateUserFromTgUser(DbUser user, CancellationToken cancellationToken = default)
    {
        var id = user.Id;
        var dbUser = await userRepository.GetAsync(id, cancellationToken);
        if (dbUser != null)
            return dbUser;

        var newUser = new DbUser()
        {
            Id = user.Id,
            Username = user.Username,
            Firstname = user.Firstname,
            Lastname = user.Lastname
        };

        return await userRepository.AddAsync(newUser, cancellationToken);
    }

    public async Task<DbUser?> FindUser(string nameOrId, CancellationToken cancellationToken = default)
    {
        if (long.TryParse(nameOrId, out long id))
            return await userRepository.GetAsync(id, cancellationToken);


        var userByName = await userRepository.Query()
            .FirstOrDefaultAsync(x => x.Username != null && x.Username.Equals(nameOrId),
                cancellationToken);

        return userByName;
    }
}