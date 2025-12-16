using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Anopin.TelegramBot.UseCases.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Anopin.TelegramBot.UseCases.Services;

public class UserHistoryService(ICalculationHistoryRepository historyRepository) : IUserHistoryService
{
    public async Task<IList<CalculationHistory>> GetUserHistory(long userId,
        CancellationToken cancellationToken = default) =>
        await historyRepository.Query()
            .Where(x => x.UserId == userId)
            .OrderBy(a => a.Id)
            .ToListAsync(cancellationToken: cancellationToken);
}