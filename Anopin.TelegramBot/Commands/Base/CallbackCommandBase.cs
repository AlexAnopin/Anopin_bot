using Anopin.TelegramBot.Commands.Interfaces;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace Anopin.TelegramBot.Commands.Base;

public abstract class CallbackCommandBase(ITelegramBotClient botClient) : CommandBase(botClient), ICallbackCommand
{
    public virtual async Task ExecuteFromCallback(CallbackQuery callback, CancellationToken cancellationToken = default)
    {
        if (callback.Message is not { } message)
            return;

        var textMessage = await GetMessageText(callback.Data, cancellationToken);
        var reply = await GetReplyMarkup(message, cancellationToken);

        await Bot.EditMessageTextAsync(message.Chat, message.MessageId, textMessage, replyMarkup: reply,
            cancellationToken: cancellationToken);
    }
}