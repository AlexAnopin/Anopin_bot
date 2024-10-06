using Telegram.Bot.Types;

namespace Anopin.TelegramBot.Commands;

public interface IMessageCommand
{
    Task Execute(Message message, CancellationToken cancellationToken);
}