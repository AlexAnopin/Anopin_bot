using Anopin.TelegramBot.Database.Models;

namespace Anopin.TelegramBot.Database.Interfaces;

public interface ICalculationHistoryRepository : IRepository<CalculationHistory, CalculationHistory>
{
    Task<IList<CalculationHistory>> GetUserHistory(long userId, CancellationToken cancellationToken =default);
}