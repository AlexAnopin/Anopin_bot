using System.Web;
using Anopin.TelegramBot.Bot.Factories.Interfaces;
using Telegram.Bot.Types.ReplyMarkups;

namespace Anopin.TelegramBot.Bot.Factories;

public class ButtonUrlFactory : IButtonUrlFactory
{
    public InlineKeyboardButton GenerateLinkWithPrefilledText(string buttonText, string url, string prefilledText)
    {
        var text = HttpUtility.HtmlEncode($"{url}?text={prefilledText}");
        return InlineKeyboardButton.WithUrl(buttonText, text);
    }
}