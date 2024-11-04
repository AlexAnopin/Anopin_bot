using Anopin.TelegramBot.Bot.CustomElements.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Telegram.Bot.Types.ReplyMarkups;

namespace Anopin.TelegramBot.Bot.CustomElements;

public class LinkButtonCustomElement : ICustomElementCreator
{
    public void AddElements(InlineKeyboardMarkup markup, NotificationCustomElement customElement)
    {
        var content = customElement.Value;
        var splitIndex = content.IndexOf(' ', StringComparison.Ordinal);
        var link = content[..splitIndex];
        var text = content[(splitIndex + 1)..];

        var button = InlineKeyboardButton.WithUrl(text, link);
        markup.AddButton(button);
    }
}