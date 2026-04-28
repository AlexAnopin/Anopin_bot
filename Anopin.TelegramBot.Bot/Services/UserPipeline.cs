using Anopin.TelegramBot.Bot.Factories.Interfaces;
using Anopin.TelegramBot.Bot.Messaging;
using Anopin.TelegramBot.Bot.Services.Interfaces;
using Anopin.TelegramBot.Bot.Utilities;
using Anopin.TelegramBot.Database.Models;
using Telegram.Bot.Types;

namespace Anopin.TelegramBot.Bot.Services;

public class UserPipeline(
    MessengerPipelineKey pipelineKey,
    ICommandFactory commandFactory,
    IChatListenerFactory chatListenerFactory)
{
    public async Task ReceiveTelegramUpdate(MessengerDispatchContext dispatchContext, Update update,
        CancellationToken cancellationToken)
    {
        if (update.Message is { } message)
            await HandleInboundMessageAsync(dispatchContext, TelegramInboundMapper.FromMessage(message),
                cancellationToken);
        else if (update.CallbackQuery is { } callbackQuery)
            await HandleInboundCallbackAsync(dispatchContext, TelegramInboundMapper.FromCallback(callbackQuery),
                cancellationToken);
    }

    public Task HandleInboundMessageAsync(MessengerDispatchContext dispatchContext,
        MessengerInboundMessage updateMessage, CancellationToken cancellationToken) =>
        ReceiveAsMessage(dispatchContext, updateMessage, cancellationToken);

    public Task HandleInboundCallbackAsync(MessengerDispatchContext dispatchContext,
        MessengerInboundCallback callbackQuery, CancellationToken cancellationToken) =>
        ReceiveAsCallback(dispatchContext, callbackQuery, cancellationToken);

    private async Task ReceiveAsMessage(MessengerDispatchContext dispatchContext,
        MessengerInboundMessage updateMessage, CancellationToken cancellationToken)
    {
        var listener = chatListenerFactory.GetListener(pipelineKey.Platform, pipelineKey.MessengerChatId);
        if (listener != null)
        {
            await ExecuteCustomListener(dispatchContext, listener, updateMessage, cancellationToken);
            return;
        }

        var messageCommand = commandFactory.GetMessageFromText(updateMessage.Text.OrEmpty());
        if (messageCommand == null)
            return;

        if (await dispatchContext.SubscriptionGate.IsChannelSubscriberAsync(updateMessage.Platform,
                pipelineKey.MessengerChatId,
                cancellationToken) == false)
        {
            var subscribeCommand = commandFactory.GetMessageCommand(BotCommands.CheckSubscribe)!;
            await subscribeCommand.ExecuteFromMessage(dispatchContext, updateMessage, cancellationToken);
            return;
        }

        await messageCommand.ExecuteFromMessage(dispatchContext, updateMessage, cancellationToken);
    }

    private async Task ReceiveAsCallback(MessengerDispatchContext dispatchContext,
        MessengerInboundCallback callbackQuery, CancellationToken cancellationToken)
    {
        var callbackData = callbackQuery.Data;
        if (string.IsNullOrEmpty(callbackData))
            return;

        if (await dispatchContext.SubscriptionGate.IsChannelSubscriberAsync(callbackQuery.Platform,
                pipelineKey.MessengerChatId,
                cancellationToken) == false)
        {
            var subscribeCommand = commandFactory.GetCallbackCommand(BotCommands.CheckSubscribe);
            await dispatchContext.Transport.AnswerCallbackQueryAsync(callbackQuery.CallbackQueryId,
                cancellationToken);

            if (callbackData != BotCommands.CheckSubscribe)
                await subscribeCommand!.ExecuteFromCallback(dispatchContext, callbackQuery, cancellationToken);
            return;
        }

        if (callbackData == BotCommands.CheckSubscribe)
        {
            var subscribeCommand = commandFactory.GetCallbackCommand(BotCommands.SuccessSubscribe);
            var startMessage = commandFactory.GetMessageCommand(BotCommands.Start);
            await subscribeCommand!.ExecuteFromCallback(dispatchContext, callbackQuery, cancellationToken);

            var mappedMessage = new MessengerInboundMessage
            {
                Platform = pipelineKey.Platform,
                MessengerChatId = pipelineKey.MessengerChatId,
                MessageId = callbackQuery.MessageId,
                Text = null,
                Username = null,
                FirstName = null,
                LastName = null,
                IsTextMessage = true
            };
            await startMessage!.ExecuteFromMessage(dispatchContext, mappedMessage, cancellationToken);
            return;
        }

        var command = callbackData.Split(':', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
        var executeCommand = commandFactory.GetCallbackCommand(command.OrEmpty());
        if (executeCommand != null)
            await executeCommand.ExecuteFromCallback(dispatchContext, callbackQuery, cancellationToken);
    }

    private async Task ExecuteCustomListener(MessengerDispatchContext dispatchContext,
        IChatCustomPipeline customPipeline, MessengerInboundMessage message,
        CancellationToken cancellationToken)
    {
        if (await dispatchContext.SubscriptionGate.IsChannelSubscriberAsync(message.Platform,
                pipelineKey.MessengerChatId,
                cancellationToken) == false)
        {
            chatListenerFactory.ClearListener(pipelineKey.Platform, pipelineKey.MessengerChatId);
            var subscribeCommand = commandFactory.GetMessageCommand(BotCommands.CheckSubscribe)!;
            await subscribeCommand.ExecuteFromMessage(dispatchContext, message, cancellationToken);
            return;
        }

        var result = await customPipeline.ExecutePipeline(message, cancellationToken);

        if (!string.IsNullOrEmpty(result.NextCommand))
        {
            var nextCommand = commandFactory.GetMessageCommand(result.NextCommand);
            if (nextCommand != null)
                await nextCommand.ExecuteFromMessage(dispatchContext, message, cancellationToken);
        }

        if (result.IsExecuted)
            chatListenerFactory.ClearListener(pipelineKey.Platform, pipelineKey.MessengerChatId);
    }
}
