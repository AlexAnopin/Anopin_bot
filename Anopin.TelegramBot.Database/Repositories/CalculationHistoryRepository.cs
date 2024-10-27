using Anopin.TelegramBot.Database.Context;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Microsoft.EntityFrameworkCore;

namespace Anopin.TelegramBot.Database.Repositories;

internal sealed class CalculationHistoryRepository(DatabaseContext database) : ICalculationHistoryRepository
{
    public async Task<IEnumerable<CalculationHistory>> GetAsync()
    {
        var history = await database.CalculationHistories.ToListAsync();
        return history;
    }

    public async Task<CalculationHistory?> GetAsync(long byId)
    {
        var history = await database.CalculationHistories.FindAsync(byId);
        return history;
    }

    public async Task<CalculationHistory> AddAsync(CalculationHistory entry)
    {
        entry.Id = 0;
        var history = await database.CalculationHistories.AddAsync(entry);
        return history.Entity;
    }

    public async Task<CalculationHistory?> UpdateAsync(CalculationHistory entry)
    {
        var history = await GetAsync(entry.Id);
        if (history == null)
            return history;

        history.CalculationId = entry.CalculationId;
        history.Request = entry.Request;
        history.Response = entry.Response;
        history.UserId = entry.UserId;

        database.CalculationHistories.Update(history);
        await database.SaveChangesAsync();

        return history;
    }

    public async Task<bool> DeleteAsync(int byId)
    {
        var history = await GetAsync(byId);
        if (history == null)
            return false;

        database.CalculationHistories.Remove(history);
        await database.SaveChangesAsync();
        return true;
    }
}