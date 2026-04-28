using Anopin.TelegramBot.Bot.Messaging;

namespace Anopin.TelegramBot.Bot.Commands.Interfaces;

public interface ICallbackCommand : IMessageCommand
{
    Task ExecuteFromCallback(MessengerDispatchContext ctx, MessengerInboundCallback callback,
        CancellationToken cancellationToken = default);
}
