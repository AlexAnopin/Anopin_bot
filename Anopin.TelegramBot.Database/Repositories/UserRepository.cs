using Anopin.TelegramBot.Database.Context;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Microsoft.EntityFrameworkCore;

namespace Anopin.TelegramBot.Database.Repositories;

internal sealed class UserRepository(DatabaseContext database) :
    RepositoryBase<DbUser>(database),
    IUserRepository
{
    public override async Task<IEnumerable<DbUser>> GetAsync(CancellationToken cancellationToken)
    {
        var allUsers = await Query()
            .OrderBy(a => a.Id)
            .ToListAsync(cancellationToken: cancellationToken);

        return allUsers;
    }
}