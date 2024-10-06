using Telegram.Bot.Types;

namespace Anopin.TelegramBot.Commands.Interfaces;

public interface ICallbackCommand : IMessageCommand
{
    Task ExecuteFromCallback(CallbackQuery callback, CancellationToken cancellationToken = default);
}