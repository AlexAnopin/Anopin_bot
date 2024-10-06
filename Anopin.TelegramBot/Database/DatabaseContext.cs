using Anopin.TelegramBot.Database.Models;
using Microsoft.EntityFrameworkCore;

namespace Anopin.TelegramBot.Database;

public class DatabaseContext(DbContextOptions<DatabaseContext> options) : DbContext(options)
{
    public DbSet<DbUser> Users { get; set; }

    public DbSet<Calculation> Calculations { get; set; }

    public DbSet<UserCalculationBalance> UserCalculationBalances { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Calculation>().HasData(
            new Calculation()
            {
                Id = 1,
                Name = "Беременность",
                QuotaPerUser = 3
            },
            new Calculation()
            {
                Id = 2,
                Name = "Замужество",
                QuotaPerUser = 3
            },
            new Calculation()
            {
                Id = 3,
                Name = "Переезд",
                QuotaPerUser = 3
            },
            new Calculation()
            {
                Id = 4,
                Name = "Карьера",
                QuotaPerUser = 3
            }
        );
    }
}