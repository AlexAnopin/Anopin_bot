using Anopin.TelegramBot.Bot.Commands.Interfaces;

namespace Anopin.TelegramBot.Bot.Factories.Interfaces;

public interface ICommandFactory
{
    ICallbackCommand? GetCallbackCommand(string command);

    IMessageCommand? GetMessageCommand(string command);
}