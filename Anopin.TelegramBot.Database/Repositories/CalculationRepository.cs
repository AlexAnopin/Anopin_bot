using Anopin.TelegramBot.Database.Context;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Microsoft.EntityFrameworkCore;

namespace Anopin.TelegramBot.Database.Repositories;

internal sealed class CalculationRepository(DatabaseContext database)
    : RepositoryBase<Calculation>(database),
        ICalculationRepository
{
    public override async Task<IEnumerable<Calculation>> GetAsync(CancellationToken cancellationToken)
    {
        var calc = await Query()
            .OrderBy(a => a.Id)
            .ToListAsync(cancellationToken: cancellationToken);
        return calc;
    }
}