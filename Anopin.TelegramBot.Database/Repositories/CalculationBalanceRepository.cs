using Anopin.TelegramBot.Database.Context;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Microsoft.EntityFrameworkCore;

namespace Anopin.TelegramBot.Database.Repositories;

internal sealed class CalculationBalanceRepository(DatabaseContext context)
    : RepositoryBase<UserCalculationBalance>(context), ICalculationBalanceRepository;