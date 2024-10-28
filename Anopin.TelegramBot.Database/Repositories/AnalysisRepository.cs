using Anopin.TelegramBot.Database.Context;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Microsoft.EntityFrameworkCore;

namespace Anopin.TelegramBot.Database.Repositories;

internal sealed class AnalysisRepository(DatabaseContext database) : IAnalysisRepository
{
    public async Task<IEnumerable<Analysis>> GetAsync()
    {
        var analyses = await database.Analyses
            .OrderBy(a => a.Id)
            .ToListAsync();
        
        return analyses;
    }

    public async Task<Analysis?> GetAsync(long byId)
    {
        var analysis = await database.Analyses.FindAsync(byId);
        return analysis;
    }

    public async Task<Analysis> AddAsync(Analysis entry)
    {
        entry.Id = 0;
        var newEntry = await database.Analyses.AddAsync(entry);
        await database.SaveChangesAsync();
        return newEntry.Entity;
    }


    public async Task<Analysis?> UpdateAsync(Analysis entry)
    {
        var analysis = await GetAsync(entry.Id);
        if (analysis == null)
            return null;

        analysis.Name = entry.Name;
        analysis.FullText = entry.FullText;
        analysis.Link = entry.Link;
        await database.SaveChangesAsync();

        return analysis;
    }

    public async Task<bool> DeleteAsync(long byId)
    {
        var analysis = await GetAsync(byId);
        if (analysis == null)
            return false;

        database.Analyses.Remove(analysis);
        await database.SaveChangesAsync();
        return true;
    }
}