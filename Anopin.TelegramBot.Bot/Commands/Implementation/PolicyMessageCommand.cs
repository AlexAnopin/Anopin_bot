using Anopin.TelegramBot.Bot.Commands.Base;
using Anopin.TelegramBot.Bot.Messaging;

namespace Anopin.TelegramBot.Bot.Commands.Implementation;

public class PolicyMessageCommand : CommandBase
{
    protected override BotParseMode ParseMode => BotParseMode.Html;

    private const string UrlLink = "https://taplink.cc/anopina/p/f847dc/";

    protected override Task<string> GetMessageText(MessengerInboundMessage? message,
        CancellationToken cancellationToken)
    {
        var text =
            $"Наша Политика конфиденциальности и Публичная Оферта находится <a href=\"{UrlLink}\"> по этой ссылке</a>";

        return Task.FromResult(text);
    }

    protected override ValueTask<BotKeyboard?> GetReplyMarkup(MessengerInboundMessage message,
        CancellationToken cancellationToken)
    {
        var kb = new BotKeyboard()
            .Add(new BotUrlButton("Открыть в браузере", UrlLink));

        return new ValueTask<BotKeyboard?>(kb);
    }
}
