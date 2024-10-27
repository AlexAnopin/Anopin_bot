using Telegram.Bot.Types;

namespace Anopin.TelegramBot.Bot.Commands.Interfaces;

public interface IMessageCommand
{
    Task ExecuteFromMessage(Message message, CancellationToken cancellationToken);
}