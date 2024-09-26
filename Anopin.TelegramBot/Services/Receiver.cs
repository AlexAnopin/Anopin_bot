using Quest.TelegramBot.Interfaces;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;

namespace Quest.TelegramBot.Services;

internal sealed class Receiver : IUpdateHandler
{
    private readonly ILogger<IUpdateHandler> _logger;
    private readonly IUpdateParser _updateParser;
    private readonly Dictionary<long, UserPipeline> _pipelines;

    public Receiver(ILogger<IUpdateHandler> logger, IUpdateParser updateParser)
    {
        _logger = logger;
        _updateParser = updateParser;
        _pipelines = new Dictionary<long, UserPipeline>(128);
    }

    public async Task HandleErrorAsync(ITelegramBotClient botClient, Exception exception, HandleErrorSource source,
        CancellationToken cancellationToken)
    {
        _logger.LogError(exception, "Handling error [{type}]", source);


        switch (exception)
        {
            case ApiRequestException apiRequestException:
                _logger.LogError("Telegram API Error: Code #{code}\n{message}", apiRequestException.ErrorCode,
                    apiRequestException.Message);
                break;
            case RequestException:
                await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);
                break;
        }
    }

    public async Task HandleUpdateAsync(
        ITelegramBotClient botClient,
        Update update,
        CancellationToken cancellationToken
    )
    {
        var messageInfo = _updateParser.GetInfo(update);
        _logger.LogDebug("Receive update (type: {type}) from {user}[{id}]",
            update.Type,
            messageInfo.Username,
            messageInfo.ChatId);

        UserPipeline? pipeline;
        pipeline = update.Message?.Text == "/start"
            ? CreateUserPipeline(botClient, messageInfo.ChatId)
            : GetUserPipeline(messageInfo.ChatId);

        if (pipeline == null)
        {
            // TODO send some message
            return;
        }


        await pipeline.ReceiveUpdate(update, cancellationToken);
    }

    private UserPipeline CreateUserPipeline(ITelegramBotClient bot, long chatId)
    {
        var pipeline = new UserPipeline(bot, chatId);
        _pipelines[chatId] = pipeline;
        return pipeline;
    }

    private UserPipeline? GetUserPipeline(long chatId) => _pipelines.GetValueOrDefault(chatId);
}