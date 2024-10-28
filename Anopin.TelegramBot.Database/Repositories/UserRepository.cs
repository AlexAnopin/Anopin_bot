using Anopin.TelegramBot.Database.Context;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Microsoft.EntityFrameworkCore;

namespace Anopin.TelegramBot.Database.Repositories;

internal sealed class UserRepository(DatabaseContext database) : IUserRepository
{
    public async Task<DbUser> GetOrCreateUserFromTgUser(DbUser user)
    {
        var id = user.Id;
        var dbUser = await GetAsync(id);
        if (dbUser != null)
            return dbUser;

        var newUser = new DbUser()
        {
            Id = user.Id,
            Username = user.Username,
            Firstname = user.Firstname,
            Lastname = user.Lastname
        };

        return await AddAsync(newUser);
    }

    public async Task<DbUser?> FindUser(string nameOrId)
    {
        if (int.TryParse(nameOrId, out int id))
            return await GetAsync(id);


        var userByName = await database.Users
            .Where(x => x.Username != null && x.Username.Equals(nameOrId))
            .FirstOrDefaultAsync();

        return userByName;
    }

    public async Task<IEnumerable<DbUser>> GetAsync()
    {
        var allUsers = await database.Users.OrderBy(a => a.Id).ToListAsync();
        return allUsers;
    }

    public async Task<DbUser?> GetAsync(long byId)
    {
        var user = await database.Users.FindAsync(byId);
        if (user != null)
            database.Entry(user).State = EntityState.Detached;
        return user;
    }

    public async Task<DbUser> AddAsync(DbUser entry)
    {
        var user = await database.Users.AddAsync(entry);
        await database.SaveChangesAsync();
        return user.Entity;
    }

    public async Task<DbUser?> UpdateAsync(DbUser entry)
    {
        var user = await GetAsync(entry.Id);
        if (user == null)
            return null;

        user.Username = entry.Username;
        user.Firstname = entry.Firstname;
        user.Lastname = entry.Lastname;

        await database.SaveChangesAsync();
        return user;
    }

    public async Task<bool> DeleteAsync(long byId)
    {
        var user = await GetAsync(byId);
        if (user == null)
            return false;

        database.Users.Remove(user);
        await database.SaveChangesAsync();
        return true;
    }
}