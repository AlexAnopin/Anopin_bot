using Anopin.TelegramBot.Bot.Factories.Interfaces;
using Anopin.TelegramBot.Bot.Services.Interfaces;
using Anopin.TelegramBot.Bot.Utilities;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace Anopin.TelegramBot.Bot.Services;

public class UserPipeline(
    long chatId,
    ITelegramBotClient telegramBot,
    ICommandFactory commandFactory,
    IChatListenerFactory chatListenerFactory,
    IBotInfoHolder botInfoHolder)
{
    public async Task ReceiveUpdate(Update update, CancellationToken cancellationToken)
    {
        if (update.Message is { } message)
            await ReceiveAsMessage(message, cancellationToken);
        else if (update.CallbackQuery is { } callbackQuery)
            await ReceiveAsCallback(callbackQuery, cancellationToken);
    }

    private async Task ReceiveAsMessage(Message updateMessage, CancellationToken cancellationToken)
    {
        var command = updateMessage.Text?.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();

        // Если установлен кастомный листенер (для даты и пр.)
        var listener = chatListenerFactory.GetListener(chatId);
        if (listener != null)
        {
            await ExecuteCustomListener(listener, updateMessage, cancellationToken);
            return;
        }

        // Иначе ищем команды из списка
        var messageCommand = commandFactory.GetMessageCommand(command.OrEmpty());
        if (messageCommand == null)
            return;


        // Если команда найдена - проверяем подписку и выполняем команду
        if (await CheckUserIsChatMember(cancellationToken) == false)
        {
            var subscribeCommand = commandFactory.GetMessageCommand(BotCommands.CheckSubscribe)!;
            await subscribeCommand.ExecuteFromMessage(updateMessage, cancellationToken);
            return;
        }

        await messageCommand.ExecuteFromMessage(updateMessage, cancellationToken);
    }

    private async Task ReceiveAsCallback(CallbackQuery callbackQuery, CancellationToken cancellationToken)
    {
        var message = callbackQuery.Message;

        var callbackData = callbackQuery.Data;
        if (string.IsNullOrEmpty(callbackData))
            return;

        if (await CheckUserIsChatMember(cancellationToken) == false)
        {
            var subscribeCommand = commandFactory.GetCallbackCommand(BotCommands.CheckSubscribe);
            await telegramBot.AnswerCallbackQueryAsync(callbackQuery.Id, cancellationToken: cancellationToken);

            if (callbackData != BotCommands.CheckSubscribe)
                await subscribeCommand!.ExecuteFromCallback(callbackQuery, cancellationToken);
            return;
        }


        if (callbackData == BotCommands.CheckSubscribe)
        {
            var subscribeCommand = commandFactory.GetCallbackCommand(BotCommands.SuccessSubscribe);
            var startMessage = commandFactory.GetMessageCommand(BotCommands.Start);
            await subscribeCommand!.ExecuteFromCallback(callbackQuery, cancellationToken);
            await startMessage!.ExecuteFromMessage(message!, cancellationToken);
            return;
        }

        var command = callbackData.Split(':', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
        var executeCommand = commandFactory.GetCallbackCommand(command.OrEmpty());
        if (executeCommand != null)
            await executeCommand.ExecuteFromCallback(callbackQuery, cancellationToken);
    }

    private async Task<bool> CheckUserIsChatMember(CancellationToken cancellationToken)
    {
        // Проверка подписки
        if (botInfoHolder.ChannelInfo == null)
            return true;

        var channelId = botInfoHolder.ChannelInfo.Id;
        ChatMember chatMember =
            await telegramBot.GetChatMemberAsync(channelId, chatId, cancellationToken: cancellationToken);

        var status = chatMember.Status;
        bool isSubscriber =
            status is ChatMemberStatus.Administrator or ChatMemberStatus.Creator or ChatMemberStatus.Member;

        return isSubscriber;
    }

    private async Task ExecuteCustomListener(IChatCustomPipeline customPipeline, Message message,
        CancellationToken cancellationToken)
    {
        // Если нет подписки - чистим листенер и выдаём сообщение
        if (await CheckUserIsChatMember(cancellationToken) == false)
        {
            chatListenerFactory.ClearListener(chatId);
            var subscribeCommand = commandFactory.GetMessageCommand(BotCommands.CheckSubscribe)!;
            await subscribeCommand.ExecuteFromMessage(message, cancellationToken);
            return;
        }


        var result = await customPipeline.ExecutePipeline(message, cancellationToken);

        if (!string.IsNullOrEmpty(result.NextCommand))
        {
            var nextCommand = commandFactory.GetMessageCommand(result.NextCommand);
            if (nextCommand != null)
                await nextCommand.ExecuteFromMessage(message, cancellationToken);
        }

        // Чистим листенер, если он исполнился!
        if (result.IsExecuted)
            chatListenerFactory.ClearListener(chatId);
    }
}