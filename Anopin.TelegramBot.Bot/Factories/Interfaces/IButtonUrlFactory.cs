using Telegram.Bot.Types.ReplyMarkups;

namespace Anopin.TelegramBot.Bot.Factories.Interfaces;

public interface IButtonUrlFactory
{
    InlineKeyboardButton GenerateLinkWithPrefilledText(string buttonText, string url, string prefilledText);
}