using Anopin.TelegramBot.Bot.Commands.Interfaces;
using Anopin.TelegramBot.Bot.Messaging;

namespace Anopin.TelegramBot.Bot.Commands.Base;

public abstract class CommandBase : IMessageCommand
{
    protected virtual BotParseMode ParseMode => BotParseMode.None;

    public virtual async Task ExecuteFromMessage(MessengerDispatchContext ctx, MessengerInboundMessage message,
        CancellationToken cancellationToken)
    {
        string textMessage = await GetMessageText(message, cancellationToken);
        BotKeyboard? reply = await GetReplyMarkup(message, cancellationToken);

        await ctx.Transport.SendMessageAsync(message.MessengerChatId, textMessage, reply, ParseMode,
            cancellationToken);
    }

    protected abstract Task<string> GetMessageText(MessengerInboundMessage? message,
        CancellationToken cancellationToken);

    protected abstract ValueTask<BotKeyboard?> GetReplyMarkup(MessengerInboundMessage message,
        CancellationToken cancellationToken);
}
