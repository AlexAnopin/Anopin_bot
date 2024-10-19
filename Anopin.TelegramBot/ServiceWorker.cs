using Anopin.TelegramBot.Services.Interfaces;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;

namespace Anopin.TelegramBot;

public sealed class ServiceWorker(
    ILogger<ServiceWorker> logger,
    ITelegramBotClient telegramBot,
    IUpdateHandler updateHandler,
    IBotInfoHolder botInfoHolder) : BackgroundService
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

        try
        {
            var botInfo = await telegramBot.GetMeAsync(stoppingToken);
            var groupInfo = await telegramBot.GetChatAsync("@anopina_ms", cancellationToken: stoppingToken);

            logger.LogInformation("Start Receive from bot: {bot_name}", botInfo.Username);
            botInfoHolder.BotUser = botInfo;
            botInfoHolder.ChannelInfo = groupInfo;
            await ReceiveLoop(stoppingToken);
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

    private async Task ReceiveLoop(CancellationToken cancellationToken)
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