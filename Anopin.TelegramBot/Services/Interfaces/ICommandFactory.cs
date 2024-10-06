using Anopin.TelegramBot.Commands.Interfaces;

namespace Anopin.TelegramBot.Services.Interfaces;

public interface ICommandFactory
{
    ICallbackCommand? GetCallbackCommand(string command);

    IMessageCommand? GetMessageCommand(string command);
}