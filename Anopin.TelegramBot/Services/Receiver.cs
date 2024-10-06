using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Interfaces;
using Anopin.TelegramBot.Services.Interfaces;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;

namespace Anopin.TelegramBot.Services;

internal sealed class Receiver(
    ILogger<IUpdateHandler> logger,
    IUpdateParser updateParser,
    IServiceProvider serviceProvider) : IUpdateHandler
{
    private readonly Dictionary<long, UserPipeline> _pipelines = new(128);

    public async Task HandleErrorAsync(ITelegramBotClient botClient, Exception exception, HandleErrorSource source,
        CancellationToken cancellationToken)
    {
        logger.LogError(exception, "Handling error [{type}]", source);


        switch (exception)
        {
            case ApiRequestException apiRequestException:
                logger.LogError("Telegram API Error: Code #{code}\n{message}", apiRequestException.ErrorCode,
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
        var messageInfo = updateParser.GetInfo(update);

        if (messageInfo == null)
            return;

        logger.LogDebug("Receive update (type: {type}) from {user}[{id}]",
            update.Type,
            messageInfo.Username,
            messageInfo.ChatId);

        var pipeline = GetOrCreateUserPipeline(botClient, messageInfo.ChatId);
        await pipeline.ReceiveUpdate(update, cancellationToken);
    }

    private UserPipeline CreateUserPipeline(ITelegramBotClient bot, long chatId)
    {
        var userRepository = serviceProvider.GetRequiredService<IUserRepository>();
        var calculationRepository = serviceProvider.GetRequiredService<ICalculationRepository>();
        var info = serviceProvider.GetRequiredService<IBotInfoHolder>();
        var escape = serviceProvider.GetRequiredService<IMarkdownEscape>();
        var pipeline = new UserPipeline(bot, chatId, userRepository, calculationRepository, escape, info);

        _pipelines[chatId] = pipeline;
        return pipeline;
    }

    private UserPipeline GetOrCreateUserPipeline(ITelegramBotClient botClient, long chatId) =>
        _pipelines.TryGetValue(chatId, out var pipeline) ? pipeline : CreateUserPipeline(botClient, chatId);
}