using Anopin.TelegramBot.Bot.Commands.Implementation;
using Anopin.TelegramBot.Bot.Commands.Implementation.Admin;
using Anopin.TelegramBot.Bot.CustomElements;
using Anopin.TelegramBot.Bot.Factories;
using Anopin.TelegramBot.Bot.Factories.Interfaces;
using Anopin.TelegramBot.Bot.Messaging;
using Anopin.TelegramBot.Bot.Services;
using Anopin.TelegramBot.Bot.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using Telegram.Bot.Polling;

namespace Anopin.TelegramBot.Bot.RegistrationUtilities;

public static class TelegramExtensions
{
    public static IServiceCollection AddTelegramBot(this IServiceCollection serviceCollection,
        IConfiguration configurationManager)
    {
        serviceCollection.Configure<BotOptions>(configurationManager.GetSection(BotOptions.Section));

        serviceCollection.AddSingleton<TelegramMessengerTransport>();

        serviceCollection.AddSingleton<ISubscriptionGate, SubscriptionGateComposite>();

        serviceCollection.AddSingleton<IRestartService, RestartService>();
        serviceCollection.AddSingleton<ITelegramBotClient, TelegramBotClient>(ctx =>
        {
            var options = ctx.GetRequiredService<IOptions<BotOptions>>().Value;
            if (string.IsNullOrEmpty(options.Credentials))
                throw new NullReferenceException("Credentials is empty is application.json");

            return new TelegramBotClient(options.Credentials);
        });


        serviceCollection.AddScoped<IButtonUrlFactory, ButtonUrlFactory>();

        serviceCollection
            .AddBotCommands()
            .AddBotPipeline()
            .AddCustomNotifications();

        return serviceCollection;
    }

    private static IServiceCollection AddCustomNotifications(this IServiceCollection serviceCollection)
    {
        // TODO serviceCollection.AddScoped<IBotNotification, BotNotification>();
        serviceCollection.AddScoped<INotificationFactory, NotificationFactory>();

        serviceCollection.AddScoped<LinkButtonCustomElement>();
        serviceCollection.AddScoped<ButtonCustomElement>();
        return serviceCollection;
    }

    private static IServiceCollection AddBotCommands(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddScoped<ICommandFactory, CommandFactory>();
        serviceCollection.AddScoped<StartMessageCommand>();
        serviceCollection.AddScoped<ServicesCommand>();
        serviceCollection.AddScoped<CalculationCommand>();
        serviceCollection.AddScoped<CheckSubscribeMessage>();
        serviceCollection.AddScoped<SendSubscribeMessage>();
        serviceCollection.AddScoped<AnalysisCommand>();
        serviceCollection.AddScoped<PolicyMessageCommand>();
        serviceCollection.AddScoped<OpenAdminPanelCommand>();

        serviceCollection.AddScoped<ClearCalculationCommand>();
        serviceCollection.AddScoped<NotificationCommand>();

        return serviceCollection;
    }

    private static IServiceCollection AddBotPipeline(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddSingleton<IBotInfoSetter, BotInfo>();
        serviceCollection.AddSingleton<IBotInfoHolder>(sp => sp.GetRequiredService<IBotInfoSetter>());
        
        serviceCollection.AddSingleton<IChatListenerFactory, ChatListenerFactory>();
        serviceCollection.AddScoped<IUpdateParser, UpdateParser>();
        serviceCollection.AddScoped<IMarkdownEscape, MarkdownEscape>();
        serviceCollection.AddScoped<IUpdateHandler, Receiver>();

        serviceCollection.AddHostedService<ServiceWorker>();

        return serviceCollection;
    }
}