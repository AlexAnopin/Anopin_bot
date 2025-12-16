using Telegram.Bot.Types.ReplyMarkups;

namespace Anopin.TelegramBot.Bot.Services.CustomElements;

public interface ICustomElement
{
    ReplyMarkup GetMarkup();

    string GetText();
}