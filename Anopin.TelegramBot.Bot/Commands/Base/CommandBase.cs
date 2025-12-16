using Anopin.TelegramBot.Bot.Commands.Interfaces;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace Anopin.TelegramBot.Bot.Commands.Base;

public abstract class CommandBase(ITelegramBotClient bot) : IMessageCommand
{
    protected ITelegramBotClient Bot { get; private set; } = bot;

    protected virtual ParseMode ParseMode { get; } = ParseMode.None;


    public virtual async Task ExecuteFromMessage(Message message, CancellationToken cancellationToken)
    {
        string textMessage = await GetMessageText(message, cancellationToken);
        ReplyMarkup reply = await GetReplyMarkup(message, cancellationToken);

        await Bot.SendMessage(message.Chat, textMessage, parseMode: ParseMode, replyMarkup: reply,
            cancellationToken: cancellationToken);
    }


    protected abstract Task<string> GetMessageText(Message? message, CancellationToken cancellationToken);
    protected abstract ValueTask<ReplyMarkup> GetReplyMarkup(Message message, CancellationToken cancellationToken);
}