using Telegram.Bot.Types;

namespace Anopin.TelegramBot.Bot.Commands.Interfaces;

public interface ICallbackCommand : IMessageCommand
{
    Task ExecuteFromCallback(CallbackQuery callback, CancellationToken cancellationToken = default);
}