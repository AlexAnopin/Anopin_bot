using Anopin.TelegramBot.Bot.Commands.Interfaces;
using Telegram.Bot.Types;

namespace Anopin.TelegramBot.Bot.Factories.Interfaces;

public interface ICommandFactory
{
    ICallbackCommand? GetCallbackCommand(string command);
    IMessageCommand? GetMessageCommand(string command);

    IMessageCommand? GetMessageFromText(string message);
    
    IEnumerable<BotCommand> GetDefaultCommands();
}