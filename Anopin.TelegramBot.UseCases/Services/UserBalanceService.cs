using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Anopin.TelegramBot.Database.Transactions;
using Anopin.TelegramBot.UseCases.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Anopin.TelegramBot.UseCases.Services;

public class UserBalanceService(
    ITransactionRepository transactionRepository,
    ICalculationRepository calculationRepository,
    ICalculationBalanceRepository calculationBalanceRepository,
    ILogger<IUserBalanceService> logger) : IUserBalanceService
{
    public async Task<IList<UserCalculationBalance>> GetBalanceForUser(long userId,
        CancellationToken cancellationToken = default)
    {
        var allCalculations = await calculationRepository.GetAsync(cancellationToken);

        var allUserCalculations = await calculationBalanceRepository.Query()
            .Where(c => c.UserId == userId)
            .OrderBy(a => a.Id)
            .ToListAsync(cancellationToken: cancellationToken);

        // Используем HashSet для быстрого поиска CalculationId
        var userCalculationIds = allUserCalculations.Select(x => x.CalculationId).ToHashSet();
        var calculationsToAdd = allCalculations.Where(x => !userCalculationIds.Contains(x.Id)).ToList();

        if (calculationsToAdd.Count == 0)
            return allUserCalculations;

        await using var transaction = await transactionRepository.BeginTransactionAsync(cancellationToken);
        try
        {
            foreach (var calculation in calculationsToAdd)
            {
                long id = calculation.Id;

                var balance = new UserCalculationBalance()
                {
                    UserId = userId,
                    CalculationId = id,
                    Quota = calculation.QuotaPerUser,
                };
                allUserCalculations.Add(balance);
                await calculationBalanceRepository.AddAsync(balance, cancellationToken);
            }

            await transactionRepository.SaveDatabaseAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return allUserCalculations;
        }
        catch (Exception e)
        {
            logger.LogError(e, "Can't create user calculation");
            await transaction.RollbackAsync(cancellationToken);
            return Array.Empty<UserCalculationBalance>();
        }
    }

    public async Task<UserCalculationBalance> GetBalanceForUserAndCalculation(long userId, long calculationId,
        CancellationToken cancellationToken = default)
    {
        var userCalculations = await GetBalanceForUser(userId, cancellationToken);
        var userBalance = userCalculations.FirstOrDefault(x => x.CalculationId == calculationId);

        if (userBalance != null) return userBalance;

        var calculation = await calculationRepository.GetAsync(calculationId, cancellationToken);
        if (calculation == null)
            throw new NullReferenceException($"Calculation with {calculationId} does not exists");

        var balance = new UserCalculationBalance()
        {
            UserId = userId,
            CalculationId = calculationId,
            Quota = calculation.QuotaPerUser
        };

        await calculationBalanceRepository.AddAsync(balance, cancellationToken);
        return balance;
    }

    public async Task ReduceUserBalance(long userId, long calculationId, CancellationToken cancellationToken = default)
    {
        var calculation = await GetBalanceForUserAndCalculation(userId, calculationId, cancellationToken);
        calculation.Quota -= 1;

        await calculationBalanceRepository.UpdateAsync(calculation, cancellationToken);
    }

    public async Task ResetUserBalance(long userId, long calculationId, CancellationToken cancellationToken = default)
    {
        await ResetUserBalanceInternal(userId, calculationId, cancellationToken);
    }

    public async Task ResetUserBalance(long userId, CancellationToken cancellationToken = default)
    {
        IList<UserCalculationBalance> userBalance = await GetBalanceForUser(userId, cancellationToken);
        foreach (var balance in userBalance)
            await ResetUserBalanceInternal(userId, balance.CalculationId, cancellationToken);
    }

    public async Task ResetUsersBalance(CancellationToken cancellationToken = default)
    {
        var calculations = await calculationRepository.GetAsync(cancellationToken);
        var calculationQuota = calculations.ToDictionary(k => k.Id, v => v.QuotaPerUser);

        await calculationBalanceRepository.Query()
            .ForEachAsync(balance =>
                    balance.Quota = calculationQuota.GetValueOrDefault(balance.CalculationId, 3),
                cancellationToken: cancellationToken);

        await transactionRepository.SaveDatabaseAsync(cancellationToken);
    }


    private async Task ResetUserBalanceInternal(long userId, long calculationId, CancellationToken cancellationToken)
    {
        var balance = await GetBalanceForUserAndCalculation(userId, calculationId, cancellationToken);
        var calculation = await calculationRepository.GetAsync(calculationId, cancellationToken);
        if (calculation == null)
            return;

        balance.Quota = calculation.QuotaPerUser;
        await calculationBalanceRepository.UpdateAsync(balance, cancellationToken);
    }
}