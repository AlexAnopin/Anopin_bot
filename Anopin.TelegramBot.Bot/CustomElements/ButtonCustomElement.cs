using Anopin.TelegramBot.Bot.CustomElements.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Telegram.Bot.Types.ReplyMarkups;

namespace Anopin.TelegramBot.Bot.CustomElements;

public class ButtonCustomElement : ICustomElementCreator
{
    public void AddElements(InlineKeyboardMarkup markup, NotificationCustomElement customElement)
    {
        var content = customElement.Value;
        var splitIndex = content.IndexOf(' ', StringComparison.Ordinal);
        var data = content[..splitIndex];
        var text = content[(splitIndex+1)..];

        var button = InlineKeyboardButton.WithCallbackData(text, data);
        markup.AddButton(button);
    }
}