using Anopin.TelegramBot.Database.Models;
using Anopin.TelegramBot.Database.Utilities;
using Microsoft.EntityFrameworkCore;

namespace Anopin.TelegramBot.Database.Context;

public class DatabaseContext(DbContextOptions<DatabaseContext> options) : DbContext(options)
{

    public DbSet<DbUser> Users { get; set; }

    public DbSet<Calculation> Calculations { get; set; }

    public DbSet<UserCalculationBalance> UserCalculationBalances { get; set; }

    public DbSet<Analysis> Analyses { get; set; }

    public DbSet<CalculationHistory> CalculationHistories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Calculation>().HasData(
            DefaultValues.GetCalculations()
        );

        modelBuilder.Entity<Analysis>().HasData(
            DefaultValues.GetAnalyses()
        );
    }
}