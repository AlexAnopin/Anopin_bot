using Anopin.TelegramBot.Bot.Commands.Implementation;
using Anopin.TelegramBot.Bot.Commands.Implementation.Admin;
using Anopin.TelegramBot.Bot.Services;
using Anopin.TelegramBot.Bot.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Anopin.TelegramBot.Bot.RegistrationUtilities;

public static class CommandRegistration
{
    public static IServiceCollection AddBotCommands(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddScoped<ICommandFactory, CommandFactory>();


        serviceCollection.AddScoped<StartMessageCommand>();
        serviceCollection.AddScoped<ServicesCommand>();
        serviceCollection.AddScoped<CalculationCommand>();
        serviceCollection.AddScoped<CheckSubscribeMessage>();
        serviceCollection.AddScoped<SendSubscribeMessage>();
        serviceCollection.AddScoped<AnalysisCommand>();

        serviceCollection.AddScoped<DropAdminCommand>();
        serviceCollection.AddScoped<IsAdminCommand>();

        return serviceCollection;
    }
}