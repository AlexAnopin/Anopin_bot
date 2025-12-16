using Anopin.TelegramBot.Database.Context;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Microsoft.EntityFrameworkCore;

namespace Anopin.TelegramBot.Database.Repositories;

internal sealed class AnalysisRepository(DatabaseContext database)
    : RepositoryBase<Analysis>(database), IAnalysisRepository
{
    public override async Task<IEnumerable<Analysis>> GetAsync(CancellationToken cancellationToken)
    {
        var analyses = await Query()
            .OrderBy(a => a.Id)
            .ToListAsync(cancellationToken: cancellationToken);

        return analyses;
    }
}