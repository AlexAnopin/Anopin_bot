using Telegram.Bot;

namespace Anopin.TelegramBot.RegistrationUtilities;

public static class TelegramExtensions
{
    public static IServiceCollection AddTelegramBot(this IServiceCollection serviceCollection,
        IConfigurationManager configurationManager)
    {
        var token = configurationManager["Credentials"];
        serviceCollection.AddTransient<ITelegramBotClient, TelegramBotClient>(_ => new TelegramBotClient(token));

        return serviceCollection;
    }
}