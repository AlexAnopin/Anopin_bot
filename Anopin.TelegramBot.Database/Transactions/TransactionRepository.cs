using System.Data;
using Anopin.TelegramBot.Database.Context;
using Microsoft.EntityFrameworkCore.Storage;

namespace Anopin.TelegramBot.Database.Transactions;

public class TransactionRepository(DatabaseContext databaseContext) : ITransactionRepository
{
    public async Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default) =>
        await databaseContext.Database.BeginTransactionAsync(cancellationToken);
    public async Task SaveDatabaseAsync(CancellationToken cancellationToken = default) =>
        await databaseContext.SaveChangesAsync(cancellationToken);
}