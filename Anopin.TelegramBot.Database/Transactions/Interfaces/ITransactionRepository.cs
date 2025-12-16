using Microsoft.EntityFrameworkCore.Storage;

namespace Anopin.TelegramBot.Database.Transactions;

public interface ITransactionRepository
{
    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task SaveDatabaseAsync(CancellationToken cancellationToken = default);
}