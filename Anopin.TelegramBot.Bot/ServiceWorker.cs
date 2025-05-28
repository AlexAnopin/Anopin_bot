using Anopin.TelegramBot.Bot.Factories.Interfaces;
using Anopin.TelegramBot.Bot.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;

namespace Anopin.TelegramBot.Bot;

public sealed class ServiceWorker(
    ILogger<ServiceWorker> logger,
    ITelegramBotClient telegramBot,
    IServiceProvider serviceProvider) : BackgroundService
{
    private static readonly ReceiverOptions ReceiverOptions = new ReceiverOptions()
    {
        AllowedUpdates = [],
        DropPendingUpdates = true,
    };

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Service started: {now}", DateTime.Now);
        stoppingToken.Register(() => logger.LogInformation("Service stopped."));
        await using AsyncServiceScope scope = serviceProvider.CreateAsyncScope();
        await ScopeJob(scope, stoppingToken);
    }

    private async Task ScopeJob(AsyncServiceScope scope, CancellationToken stoppingToken)
    {
        try
        {
            var updateHandler = scope.ServiceProvider.GetRequiredService<IUpdateHandler>();
            var botInfoHolder = scope.ServiceProvider.GetRequiredService<IBotInfoHolder>();

            var botInfo = await telegramBot.GetMeAsync(stoppingToken);
            var groupInfo = await telegramBot.GetChatAsync("@anopina_ms", cancellationToken: stoppingToken);


            var commandFactory = scope.ServiceProvider.GetRequiredService<ICommandFactory>();
            await telegramBot.SetMyCommandsAsync(commandFactory.GetDefaultCommands(), cancellationToken: stoppingToken);

            logger.LogInformation("Start Receive from bot: {bot_name}", botInfo.Username);
            botInfoHolder.BotUser = botInfo;
            botInfoHolder.ChannelInfo = groupInfo;
            await ReceiveLoop(updateHandler, stoppingToken);
        }
        catch (TaskCanceledException)
        {
            // ignore if operation cancelled
        }
        catch (Exception e)
        {
            logger.LogError(e, "Error when execute service");
            Environment.Exit(1);
        }
    }

    private async Task ReceiveLoop(IUpdateHandler updateHandler, CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                await telegramBot.ReceiveAsync(
                    updateHandler: updateHandler,
                    receiverOptions: ReceiverOptions,
                    cancellationToken: cancellationToken);
            }
            catch (Exception e)
            {
                logger.LogError(e, "Error when receive message");
                await Task.Delay(TimeSpan.FromSeconds(3), cancellationToken);
            }
        }
    }
}