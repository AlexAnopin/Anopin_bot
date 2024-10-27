using Anopin.TelegramBot.Bot.Commands.Interfaces;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace Anopin.TelegramBot.Bot.Commands.Base;

public abstract class CallbackCommandBase(ITelegramBotClient botClient) : CommandBase(botClient), ICallbackCommand
{
    public virtual async Task ExecuteFromCallback(CallbackQuery callback, CancellationToken cancellationToken = default)
    {
        if (callback.Message is not { } message)
            return;

        // TODO костыль, чтобы передать callback data
        message.AuthorSignature = callback.Data;
        
        var textMessage = await GetMessageText(message, cancellationToken);
        var reply = await GetReplyMarkup(message, cancellationToken);

        await Bot.EditMessageTextAsync(message.Chat, message.MessageId, textMessage, replyMarkup: reply,
            cancellationToken: cancellationToken);
    }
}