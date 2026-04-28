using Anopin.TelegramBot.Bot.Commands.Base;
using Anopin.TelegramBot.Bot.Messaging;

namespace Anopin.TelegramBot.Bot.Commands.Implementation;

public class SendSubscribeMessage : CallbackCommandBase
{
    protected override Task<string> GetMessageText(MessengerInboundMessage? data, CancellationToken cancellationToken)
    {
        const string textMessage = "Вижу твою подписку, лови подарочек!\nДержи, этот гайд по талантам для тебя. " +
                                   "Ты сможешь узнать свой потенциал, сильные стороны, которые помогут тебе в реализации.";
        return Task.FromResult(textMessage);
    }

    protected override ValueTask<BotKeyboard?> GetReplyMarkup(MessengerInboundMessage message,
        CancellationToken cancellationToken)
    {
        var kb = new BotKeyboard()
            .Add(new BotUrlButton("Перейти", "https://t.me/anopina_ms/96"));

        return new ValueTask<BotKeyboard?>(kb);
    }
}
