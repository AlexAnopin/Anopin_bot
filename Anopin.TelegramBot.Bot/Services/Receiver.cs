using Anopin.TelegramBot.Bot.Factories.Interfaces;
using Anopin.TelegramBot.Bot.Services.Interfaces;
using Anopin.TelegramBot.Database.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;

namespace Anopin.TelegramBot.Bot.Services;

internal sealed class Receiver(
    ILogger<IUpdateHandler> logger,
    IUpdateParser updateParser,
    IUserRepository userRepository,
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

        var user = await userRepository.GetAsync(messageInfo.ChatId);

        if (user != null)
        {
            user.LastMessage = DateTime.UtcNow;
            user.Firstname = messageInfo.Firstname ?? user.Firstname;
            user.Lastname = messageInfo.Lastname ?? user.Lastname;
            user.Username = messageInfo.Username ?? user.Username;
            await userRepository.UpdateAsync(user);
        }
        
        var pipeline = GetOrCreateUserPipeline(botClient, messageInfo.ChatId);
        await pipeline.ReceiveUpdate(update, cancellationToken);
    }

    private UserPipeline CreateUserPipeline(ITelegramBotClient bot, long chatId)
    {
        var info = serviceProvider.GetRequiredService<IBotInfoHolder>();
        var factory = serviceProvider.GetRequiredService<ICommandFactory>();
        var chatFactory = serviceProvider.GetRequiredService<IChatListenerFactory>();

        var pipeline = new UserPipeline(chatId, bot, factory, chatFactory, info);

        _pipelines[chatId] = pipeline;
        return pipeline;
    }

    private UserPipeline GetOrCreateUserPipeline(ITelegramBotClient botClient, long chatId) =>
        _pipelines.TryGetValue(chatId, out var pipeline) ? pipeline : CreateUserPipeline(botClient, chatId);
}