using Anopin.TelegramBot.Commands.Implementation;
using Anopin.TelegramBot.Commands.Implementation.Admin;
using Anopin.TelegramBot.Services;
using Anopin.TelegramBot.Services.Interfaces;

namespace Anopin.TelegramBot.RegistrationUtilities;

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

        return serviceCollection;
    }
}