using Anopin.TelegramBot.Database.Interfaces;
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
    
    public DbSet<Notification> Notifications { get; set; }
    
    public DbSet<CustomElement> CustomElements { get; set; }
    
    public DbSet<NotificationCustomElement> NotificationCustomElements { get; set; }
    
    public DbSet<UserNotification> UserNotifications { get; set; }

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

    public override int SaveChanges()
    {
        // UpdateTimes();
        return base.SaveChanges();
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // UpdateTimes();
        return await base.SaveChangesAsync(cancellationToken);
    }

    private void UpdateTimes()
    {
        var entities = ChangeTracker.Entries()
            .Where(e => e.Entity is ITrackableEntry)
            .Where(e => e.State is EntityState.Added or EntityState.Modified);

        var now = DateTime.UtcNow;
        foreach (var entity in entities)
        {
            var trackedEntry = (entity.Entity as ITrackableEntry)!;

            if (entity.State == EntityState.Added)
                trackedEntry.CreatedAt = now;

            trackedEntry.UpdatedAt = now;
        }
    }
}