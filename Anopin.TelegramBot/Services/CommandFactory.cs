using Anopin.TelegramBot.Commands.Implementation;
using Anopin.TelegramBot.Commands.Implementation.Admin;
using Anopin.TelegramBot.Commands.Interfaces;
using Anopin.TelegramBot.Services.Interfaces;
using Anopin.TelegramBot.Utilities;

namespace Anopin.TelegramBot.Services;

public class CommandFactory(IServiceProvider serviceProvider) : ICommandFactory
{
    private readonly Dictionary<string, Type> _commands = new Dictionary<string, Type>()
    {
        [BotCommands.Start] = typeof(StartMessageCommand),
        [BotCommands.Calculation] = typeof(CalculationCommand),
        [BotCommands.ListServices] = typeof(ServicesCommand),
        [BotCommands.CheckSubscribe] = typeof(CheckSubscribeMessage),
        [BotCommands.Analysis] = typeof(AnalysisCommand),
        [BotCommands.SuccessSubscribe] = typeof(SendSubscribeMessage),
        [BotCommands.DropAdmin] = typeof(DropAdminCommand),
    };
    

    public ICallbackCommand? GetCallbackCommand(string command) =>
        GetCommand<ICallbackCommand>(command, _commands);

    public IMessageCommand? GetMessageCommand(string command) =>
        GetCommand<IMessageCommand>(command, _commands);

    private T? GetCommand<T>(string command, Dictionary<string, Type> dictionary) where T : IMessageCommand
    {
        if (dictionary.TryGetValue(command, out var commandType) == false)
            return default;

        object objectCommand = serviceProvider.GetRequiredService(commandType);
        return (T) objectCommand;
    }
}