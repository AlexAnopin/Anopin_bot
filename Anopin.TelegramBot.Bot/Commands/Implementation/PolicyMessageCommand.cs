using Anopin.TelegramBot.Bot.Commands.Base;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace Anopin.TelegramBot.Bot.Commands.Implementation;

public class PolicyMessageCommand(ITelegramBotClient bot) : CommandBase(bot)
{
    protected override ParseMode ParseMode => ParseMode.Html;

    private const string UrlLink = "https://taplink.cc/anopina/p/f847dc/";

    protected override Task<string> GetMessageText(Message? message, CancellationToken cancellationToken)
    {
        var text = $"Наша Политика конфиденциальности и Публичная Оферта находится <a href=\"{UrlLink}\"> по этой ссылке</a>";

        return Task.FromResult(text);
    }

    protected override ValueTask<ReplyMarkup> GetReplyMarkup(Message message, CancellationToken cancellationToken)
    {
        return new ValueTask<ReplyMarkup>(new InlineKeyboardMarkup(
            InlineKeyboardButton.WithUrl("Открыть в браузере", UrlLink)));
    }
}