using Telegram.Bot.Types;

namespace Anopin.TelegramBot.Commands;

public interface ICallbackCommand
{
    Task Execute(CallbackQuery callback, CancellationToken cancellationToken = default);
}