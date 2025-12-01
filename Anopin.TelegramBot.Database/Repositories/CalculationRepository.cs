using Anopin.TelegramBot.Database.Context;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Anopin.TelegramBot.Database.Repositories;

internal sealed class CalculationRepository(DatabaseContext database, ILogger<ICalculationRepository> logger)
    : ICalculationRepository
{
    public async Task<IList<UserCalculationBalance>> GetBalanceForUser(long userId,
        CancellationToken cancellationToken = default)
    {
        var allCalculations = (await GetAsync()).ToList();

        var allUserCalculations = await database.UserCalculationBalances
            .Where(c => c.UserId == userId)
            .OrderBy(a => a.Id)
            .ToListAsync(cancellationToken: cancellationToken);


        // Используем HashSet для быстрого поиска CalculationId
        var userCalculationIds = allUserCalculations.Select(x => x.CalculationId).ToHashSet();

        var calculationsToAdd = allCalculations.Where(x => !userCalculationIds.Contains(x.Id)).ToList();

        if (calculationsToAdd.Count == 0)
            return allUserCalculations;

        await using var transaction = await database.Database.BeginTransactionAsync(cancellationToken);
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
                await database.UserCalculationBalances.AddAsync(balance, cancellationToken);
            }

            await database.Database.CommitTransactionAsync(cancellationToken);
        }
        catch (Exception e)
        {
            logger.LogError(e, "Can't create user calculation");
            await database.Database.RollbackTransactionAsync(cancellationToken);
            return Array.Empty<UserCalculationBalance>();
        }


        await database.SaveChangesAsync(cancellationToken);
        return allUserCalculations;
    }

    public async Task<UserCalculationBalance> GetBalanceForUserAndCalculation(long userId, long calculationId,
        CancellationToken cancellationToken = default)
    {
        var userCalculations = await GetBalanceForUser(userId, cancellationToken);
        var userBalance = userCalculations.FirstOrDefault(x => x.CalculationId == calculationId);

        if (userBalance != null) return userBalance;

        var calculation = await GetAsync(calculationId);
        if (calculation == null)
            throw new NullReferenceException($"Calculation with {calculationId} does not exists");

        var balance = new UserCalculationBalance()
        {
            UserId = userId,
            CalculationId = calculationId,
            Quota = calculation.QuotaPerUser
        };
        await database.UserCalculationBalances.AddAsync(balance, cancellationToken);
        await database.SaveChangesAsync(cancellationToken);
        return balance;
    }

    public async Task ReduceUserBalance(long userId, long calculationId, CancellationToken cancellationToken = default)
    {
        var calculation = await GetBalanceForUserAndCalculation(userId, calculationId, cancellationToken);
        calculation.Quota -= 1;

        database.UserCalculationBalances.Update(calculation);
        await database.SaveChangesAsync(cancellationToken);
    }

    public async Task ResetUserBalance(long userId, long calculationId, CancellationToken cancellationToken = default)
    {
        await ResetUserBalanceInternal(userId, calculationId, cancellationToken);
        await database.SaveChangesAsync(cancellationToken);
    }

    public async Task ResetUserBalance(long userId, CancellationToken cancellationToken = default)
    {
        IList<UserCalculationBalance> userBalance = await GetBalanceForUser(userId, cancellationToken);
        foreach (var balance in userBalance)
            await ResetUserBalanceInternal(userId, balance.CalculationId, cancellationToken);


        await database.SaveChangesAsync(cancellationToken);
    }

    public async Task ResetUsersBalance(CancellationToken cancellationToken = default)
    {
        var calculations = await database.Calculations.ToListAsync(cancellationToken: cancellationToken);
        var calculationQuota = calculations.ToDictionary(k => k.Id, v => v.QuotaPerUser);

        await database.UserCalculationBalances
            .AsQueryable()
            .ForEachAsync(balance =>
                    balance.Quota = calculationQuota.GetValueOrDefault(balance.CalculationId, 3),
                cancellationToken: cancellationToken);

        await database.SaveChangesAsync(cancellationToken);
    }

    public async Task<IEnumerable<Calculation>> GetAsync()
    {
        var calc = await database.Calculations
            .OrderBy(a => a.Id)
            .ToListAsync();

        return calc;
    }

    public async Task<Calculation?> GetAsync(long byId)
    {
        var calculation = await database.Calculations.FindAsync(byId);
        return calculation;
    }

    public async Task<Calculation> AddAsync(Calculation entry)
    {
        entry.Id = 0;
        var calculation = await database.Calculations.AddAsync(entry);
        await database.SaveChangesAsync();
        return calculation.Entity;
    }

    public async Task<Calculation?> UpdateAsync(Calculation entry)
    {
        var calculation = await GetAsync(entry.Id);
        if (calculation == null)
            return null;

        database.Calculations.Update(entry);
        await database.SaveChangesAsync();

        return entry;
    }

    public async Task<bool> DeleteAsync(long byId)
    {
        var calculation = await GetAsync(byId);
        if (calculation == null)
            return false;

        database.Calculations.Remove(calculation);
        await database.SaveChangesAsync();
        return true;
    }


    private async Task ResetUserBalanceInternal(long userId, long calculationId, CancellationToken cancellationToken)
    {
        var balance = await GetBalanceForUserAndCalculation(userId, calculationId, cancellationToken);
        var calculation = await GetAsync(calculationId);
        if (calculation == null)
            return;

        balance.Quota = calculation.QuotaPerUser;
        database.UserCalculationBalances.Update(balance);
    }
}