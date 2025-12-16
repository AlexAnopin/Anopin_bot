using Anopin.TelegramBot.Database.Context;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Microsoft.EntityFrameworkCore;

namespace Anopin.TelegramBot.Database.Repositories;

internal sealed class CalculationHistoryRepository(DatabaseContext database)
    : RepositoryBase<CalculationHistory>(database), ICalculationHistoryRepository
{
    public override async Task<IEnumerable<CalculationHistory>> GetAsync(CancellationToken cancellationToken)
    {
        var history = await Query()
            .OrderBy(a => a.Id)
            .ToListAsync(cancellationToken: cancellationToken);

        return history;
    }
}