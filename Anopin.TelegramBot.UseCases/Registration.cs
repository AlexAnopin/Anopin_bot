using Anopin.TelegramBot.UseCases.Services;
using Anopin.TelegramBot.UseCases.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Anopin.TelegramBot.UseCases;

public static class Registration
{
    public static IServiceCollection AddUseCases(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddScoped<INotificationService, NotificationService>();
        serviceCollection.AddScoped<IUserBalanceService, UserBalanceService>();
        serviceCollection.AddScoped<IUserService, UserService>();
        serviceCollection.AddScoped<IUserHistoryService, UserHistoryService>();

        return serviceCollection;
    }
}