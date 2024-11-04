using Anopin.TelegramBot.Database.Models;
using Telegram.Bot.Types.ReplyMarkups;

namespace Anopin.TelegramBot.Bot.CustomElements.Interfaces;

public interface ICustomElementCreator
{
    void AddElements(InlineKeyboardMarkup markup, NotificationCustomElement customElement);
}