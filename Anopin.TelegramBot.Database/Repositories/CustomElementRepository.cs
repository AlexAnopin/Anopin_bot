using Anopin.TelegramBot.Database.Context;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Microsoft.EntityFrameworkCore;

namespace Anopin.TelegramBot.Database.Repositories;

public class CustomElementRepository(DatabaseContext database) : ICustomElementRepository
{
    public async Task<IEnumerable<CustomElement>> GetAsync()
    {
        var elements = await database.CustomElements.ToListAsync();
        return elements;
    }

    public async Task<CustomElement?> GetAsync(long byId)
    {
        var element = await database.CustomElements.FindAsync(byId);
        return element;
    }

    public async Task<CustomElement> AddAsync(CustomElement entry)
    {
        var element = await database.CustomElements.AddAsync(entry);
        await database.SaveChangesAsync();
        return element.Entity;
    }

    public async Task<CustomElement?> UpdateAsync(CustomElement entry)
    {
        var element = await GetAsync(entry.Id);
        if (element == null)
            return null;

        var entity = database.CustomElements.Update(entry);
        await database.SaveChangesAsync();
        return entity.Entity;
    }

    public async Task<bool> DeleteAsync(long byId)
    {
        var element = await GetAsync(byId);
        if (element == null)
            return true;

        database.CustomElements.Remove(element);
        await database.SaveChangesAsync();
        return true;
    }
}