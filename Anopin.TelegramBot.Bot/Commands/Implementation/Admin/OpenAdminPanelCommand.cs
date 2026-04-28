using Anopin.TelegramBot.Bot.Commands.Interfaces;
using Anopin.TelegramBot.Bot.Messaging;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;

namespace Anopin.TelegramBot.Bot.Commands.Implementation.Admin;

public class OpenAdminPanelCommand(IUserRepository userRepository) : IMessageCommand
{
    public async Task ExecuteFromMessage(MessengerDispatchContext ctx, MessengerInboundMessage message,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByMessengerAsync(message.Platform, message.MessengerChatId,
            cancellationToken);
        if (user is not { IsAdmin: true })
            return;

        var content =
            "Перед тем, как перейти по ссылке убедить, что <i>WireGuard</i> включён и установлено соединение:\n" +
            "<b>Status: </b> \u2705 Active.";

        var kb = new BotKeyboard()
            .Add(new BotUrlButton("Админ-панель", "http://backend-service.api:5000/"));

        await ctx.Transport.SendMessageAsync(message.MessengerChatId, content, kb, BotParseMode.Html,
            cancellationToken);
    }
}
