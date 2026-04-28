using Anopin.TelegramBot.Bot.Messaging;

namespace Anopin.TelegramBot.Bot.Commands.Interfaces;

public interface IMessageCommand
{
    Task ExecuteFromMessage(MessengerDispatchContext ctx, MessengerInboundMessage message,
        CancellationToken cancellationToken);
}
