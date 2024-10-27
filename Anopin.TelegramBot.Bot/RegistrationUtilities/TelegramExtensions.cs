using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Telegram.Bot;

namespace Anopin.TelegramBot.Bot.RegistrationUtilities;

public static class TelegramExtensions
{
    public static IServiceCollection AddTelegramBot(this IServiceCollection serviceCollection,
        IConfiguration configurationManager)
    {
        var token = configurationManager["Credentials"];
        if (string.IsNullOrEmpty(token))
            throw new NullReferenceException("Credentials is empty is application.json");
        
        serviceCollection.AddSingleton<ITelegramBotClient, TelegramBotClient>(_ => new TelegramBotClient(token));

        return serviceCollection;
    }
}