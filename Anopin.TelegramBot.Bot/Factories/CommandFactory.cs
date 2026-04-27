using Anopin.TelegramBot.Bot.Commands.Implementation;
using Anopin.TelegramBot.Bot.Commands.Implementation.Admin;
using Anopin.TelegramBot.Bot.Commands.Interfaces;
using Anopin.TelegramBot.Bot.Factories.Interfaces;
using Anopin.TelegramBot.Bot.Utilities;
using Microsoft.Extensions.DependencyInjection;
using Telegram.Bot.Types;

namespace Anopin.TelegramBot.Bot.Factories;

public class CommandFactory(IServiceProvider serviceProvider) : ICommandFactory
{
    private readonly Dictionary<string, Type> _commands = new Dictionary<string, Type>()
    {
        // Callback commands ( started with '/' )
        [BotCommands.Start] = typeof(StartMessageCommand),
        [BotCommands.Calculation] = typeof(CalculationCommand),
        [BotCommands.ListServices] = typeof(ServicesCommand),
        [BotCommands.CheckSubscribe] = typeof(CheckSubscribeMessage),
        [BotCommands.Analysis] = typeof(AnalysisCommand),
        [BotCommands.SuccessSubscribe] = typeof(SendSubscribeMessage),
        [BotCommands.Policy] = typeof(PolicyMessageCommand),
        [BotCommands.AdminPanel] = typeof(OpenAdminPanelCommand),
        // ["/send"] = typeof(NotificationCommand),
        // ["/clear"] = typeof(ClearCalculationCommand),
    };

    private readonly Dictionary<string, string> _defaultCommands = new()
    {
        [BotCommands.Start] = BotCommands.StartText,
        [BotCommands.Calculation] = BotCommands.CalculationText,
        [BotCommands.ListServices] = BotCommands.ListServicesText,
        [BotCommands.Policy] = BotCommands.PolicyText,
    };


    public ICallbackCommand? GetCallbackCommand(string command) =>
        GetCommand<ICallbackCommand>(command, _commands);

    public IMessageCommand? GetMessageCommand(string command) =>
        GetCommand<IMessageCommand>(command, _commands);

    public IMessageCommand? GetMessageFromText(string message)
    {
        var command = message.Split(' ', StringSplitOptions.RemoveEmptyEntries).First();
        var messageCommand = GetCommand<IMessageCommand>(command, _commands);
        if (messageCommand != null)
            return messageCommand;

        foreach (var defaultCommand in _defaultCommands)
        {
            if (message.Equals(defaultCommand.Value, StringComparison.InvariantCultureIgnoreCase))
                return GetCommand<IMessageCommand>(defaultCommand.Key, _commands);
        }

        return null;
    }

    public IEnumerable<BotCommand> GetDefaultCommands()
    {
        foreach (var defaultCommand in _defaultCommands)
        {
            var command = new BotCommand()
            {
                Command = defaultCommand.Key,
                Description = defaultCommand.Value
            };

            yield return command;
        }
    }

    private T? GetCommand<T>(string command, Dictionary<string, Type> dictionary) where T : IMessageCommand
    {
        if (dictionary.TryGetValue(command, out var commandType) == false)
            return default;

        object objectCommand = serviceProvider.GetRequiredService(commandType);
        return (T) objectCommand;
    }
}