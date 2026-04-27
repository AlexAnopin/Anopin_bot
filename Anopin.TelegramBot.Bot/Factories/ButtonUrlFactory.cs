using System.Web;
using Anopin.TelegramBot.Bot.Factories.Interfaces;
using Telegram.Bot.Types.ReplyMarkups;

namespace Anopin.TelegramBot.Bot.Factories;

public class ButtonUrlFactory : IButtonUrlFactory
{
    public InlineKeyboardButton GenerateLinkWithPrefilledText(string buttonText, string url, string prefilledText)
    {
        var link = GenerateUri(url, prefilledText);
        return InlineKeyboardButton.WithUrl(buttonText, link);
    }


    private static string GenerateUri(string url, string text)
    {
        var encodeText = HttpUtility.HtmlEncode(text);
        var uri = new UriBuilder(url);
        if (uri.Host == "t.me")
        {
            var path = uri.Path[1..];
            return new UriBuilder($"tg://resolve?domain={path}&text={encodeText}").ToString();
        }

        uri.Query += ($"&text={text}");
        return uri.ToString();
    }
}