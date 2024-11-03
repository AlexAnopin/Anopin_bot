using Anopin.TelegramBot.Bot.Services;
using Anopin.TelegramBot.Bot.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Telegram.Bot.Polling;

namespace Anopin.TelegramBot.Bot.RegistrationUtilities;

public static class PipelineRegistration
{
    public static IServiceCollection AddBotPipeline(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddScoped<IChatListenerFactory, ChatListenerFactory>();
        serviceCollection.AddScoped<IBotInfoHolder, BotInfo>();
        serviceCollection.AddScoped<IUpdateParser, UpdateParser>();
        serviceCollection.AddScoped<IMarkdownEscape, MarkdownEscape>();
        serviceCollection.AddScoped<IUpdateHandler, Receiver>();


        serviceCollection.AddScoped<IBotNotification, BotNotification>();

        serviceCollection.AddHostedService<ServiceWorker>();

        return serviceCollection;
    }
}