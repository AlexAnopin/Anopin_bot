using Anopin.TelegramBot.Database.Context;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Repositories;
using Anopin.TelegramBot.Database.Transactions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Anopin.TelegramBot.Database;

public static class Registration
{
    public static IServiceCollection RegisterDatabase(this IServiceCollection serviceCollection,
        IConfiguration configuration)
    {
        string connectionString = configuration.GetConnectionString("Default") ??
                                  throw new Exception("Connection string 'Default' not found.");

        serviceCollection.AddDbContext<DatabaseContext>(opt => opt.UseNpgsql(connectionString));
        serviceCollection.AddScoped<IUserRepository, UserRepository>();
        serviceCollection.AddScoped<ICalculationRepository, CalculationRepository>();
        serviceCollection.AddScoped<IAnalysisRepository, AnalysisRepository>();
        serviceCollection.AddScoped<ICalculationHistoryRepository, CalculationHistoryRepository>();
        serviceCollection.AddScoped<ICalculationBalanceRepository, CalculationBalanceRepository>();
        serviceCollection.AddScoped<INotificationRepository, NotificationRepository>();
        serviceCollection.AddScoped<INotificationContentRepository, NotificationContentRepository>();
        serviceCollection.AddScoped<INotificationElementRepository, NotificationElementRepository>();
        serviceCollection.AddScoped<IUserNotificationRepository, UserNotificationRepository>();
        serviceCollection.AddScoped<ITransactionRepository, TransactionRepository>();

        return serviceCollection;
    }

    public static IServiceCollection RegisterDatabaseForIdentity(this IServiceCollection serviceCollection,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Auth") ??
                               throw new InvalidOperationException("Connection string 'Auth' not found.");

        serviceCollection.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString));

        serviceCollection.AddDatabaseDeveloperPageExceptionFilter();

        serviceCollection.AddDefaultIdentity<IdentityUser>(options =>
            {
                options.SignIn.RequireConfirmedEmail = false;
                options.User.RequireUniqueEmail = false;
                options.SignIn.RequireConfirmedAccount = true;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>();

        return serviceCollection;
    }
}