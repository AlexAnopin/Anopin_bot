using Anopin.TelegramBot.Bot.Commands.Base;
using Anopin.TelegramBot.Bot.Messaging;
using Anopin.TelegramBot.Bot.Utilities;

namespace Anopin.TelegramBot.Bot.Commands.Implementation;

public class CheckSubscribeMessage : CallbackCommandBase
{
    protected override Task<string> GetMessageText(MessengerInboundMessage? data, CancellationToken cancellationToken)
    {
        const string textMessage = "Привет! давай для начала проверим твою подписку на мой канал";
        return Task.FromResult(textMessage);
    }

    protected override ValueTask<BotKeyboard?> GetReplyMarkup(MessengerInboundMessage message,
        CancellationToken cancellationToken)
    {
        var kb = new BotKeyboard()
            .Add(new BotUrlButton("Подписаться", "https://t.me/anopina_ms"))
            .NewRow()
            .Add(new BotCallbackButton("Проверить подписку", BotCommands.Start));

        return new ValueTask<BotKeyboard?>(kb);
    }
}
