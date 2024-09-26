using Telegram.Bot;
using Telegram.Bot.Polling;

namespace Quest.TelegramBot;

public sealed class ServiceWorker : BackgroundService
{
    private readonly ILogger<ServiceWorker> _logger;
    private readonly ITelegramBotClient _telegramBot;
    private readonly IUpdateHandler _updateHandler;

    private static readonly ReceiverOptions ReceiverOptions = new ReceiverOptions()
    {
        AllowedUpdates = [],
        DropPendingUpdates = true,
    };

    public ServiceWorker(ILogger<ServiceWorker> logger, ITelegramBotClient telegramBot, IUpdateHandler updateHandler)
    {
        _logger = logger;
        _telegramBot = telegramBot;
        _updateHandler = updateHandler;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Service started: {now}", DateTime.Now);
        stoppingToken.Register(() => _logger.LogInformation("Service stopped."));

        try
        {
            var botInfo = await _telegramBot.GetMeAsync(stoppingToken);
            _logger.LogInformation("Start Receive from bot: {bot_name}", botInfo.Username);
            await ReceiveLoop(stoppingToken);
        }
        catch (TaskCanceledException)
        {
            // ignore if operation cancelled
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error when execute service");
            Environment.Exit(1);
        }
    }

    private async Task ReceiveLoop(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                await _telegramBot.ReceiveAsync(
                    updateHandler: _updateHandler,
                    receiverOptions: ReceiverOptions,
                    cancellationToken: cancellationToken);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error when receive message");
                await Task.Delay(TimeSpan.FromSeconds(3), cancellationToken);
            }
        }
    }
}