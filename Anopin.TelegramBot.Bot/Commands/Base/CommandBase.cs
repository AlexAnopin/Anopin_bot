using Anopin.TelegramBot.Bot.Commands.Interfaces;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace Anopin.TelegramBot.Bot.Commands.Base;

public abstract class CommandBase(ITelegramBotClient bot) : IMessageCommand
{
    protected ITelegramBotClient Bot { get; private set; } = bot;


    public virtual async Task ExecuteFromMessage(Message message, CancellationToken cancellationToken)
    {
        string textMessage = await GetMessageText(message, cancellationToken);
        IReplyMarkup reply = await GetReplyMarkup(message, cancellationToken);

        await Bot.SendTextMessageAsync(message.Chat, textMessage, replyMarkup: reply,
            cancellationToken: cancellationToken);
    }


    protected abstract Task<string> GetMessageText(Message? message, CancellationToken cancellationToken);
    protected abstract Task<InlineKeyboardMarkup> GetReplyMarkup(Message message, CancellationToken cancellationToken);
}