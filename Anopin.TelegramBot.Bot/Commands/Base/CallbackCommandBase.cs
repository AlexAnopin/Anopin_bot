using Anopin.TelegramBot.Bot.Commands.Interfaces;
using Anopin.TelegramBot.Bot.Messaging;

namespace Anopin.TelegramBot.Bot.Commands.Base;

public abstract class CallbackCommandBase : CommandBase, ICallbackCommand
{
    public virtual async Task ExecuteFromCallback(MessengerDispatchContext ctx, MessengerInboundCallback callback,
        CancellationToken cancellationToken = default)
    {
        var envelope = new MessengerInboundMessage
        {
            Platform = callback.Platform,
            MessengerChatId = callback.MessengerChatId,
            MessageId = callback.MessageId,
            Text = null,
            Username = null,
            FirstName = null,
            LastName = null,
            IsTextMessage = true
        };

        var textMessage = await GetMessageText(envelope, cancellationToken);
        var reply = await GetReplyMarkup(envelope, cancellationToken);

        var hasKeyboard = reply is { Rows.Count: > 0 };

        if (hasKeyboard)
        {
            await ctx.Transport.EditMessageTextAsync(callback.MessengerChatId, callback.MessageId, textMessage, reply,
                ParseMode, cancellationToken);
        }
        else
        {
            await ctx.Transport.DeleteMessageAsync(callback.MessengerChatId, callback.MessageId, cancellationToken);
            await ctx.Transport.SendMessageAsync(callback.MessengerChatId, textMessage, reply, ParseMode,
                cancellationToken);
        }
    }
}
