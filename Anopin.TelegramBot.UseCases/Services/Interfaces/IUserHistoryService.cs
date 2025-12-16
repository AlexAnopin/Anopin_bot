using Anopin.TelegramBot.Database.Models;

namespace Anopin.TelegramBot.UseCases.Services.Interfaces;

public interface IUserHistoryService
{
    Task<IList<CalculationHistory>> GetUserHistory(long userId, CancellationToken cancellationToken = default);
}