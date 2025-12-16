using Anopin.TelegramBot.Database.Models;

namespace Anopin.TelegramBot.UseCases.Services.Interfaces;

public interface IUserBalanceService
{
    Task<IList<UserCalculationBalance>> GetBalanceForUser(long userId, CancellationToken cancellationToken = default);

    Task<UserCalculationBalance> GetBalanceForUserAndCalculation(long userId, long calculationId,
        CancellationToken cancellationToken = default);

    Task ReduceUserBalance(long userId, long calculationId, CancellationToken cancellationToken = default);

    Task ResetUserBalance(long userId, long calculationId, CancellationToken cancellationToken = default);

    Task ResetUserBalance(long userId, CancellationToken cancellationToken = default);

    Task ResetUsersBalance(CancellationToken cancellationToken = default);
}