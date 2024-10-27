using Telegram.Bot.Types.ReplyMarkups;

namespace Anopin.TelegramBot.Bot.Utilities;

public static class InlineExtensions
{
    public static InlineKeyboardMarkup CreateMarkup<T>(
        this IEnumerable<T> list,
        Func<T, InlineKeyboardButton> func,
        int columns = 2)
    {
        int index = 0;
        InlineKeyboardMarkup markup = new InlineKeyboardMarkup();
        foreach (var obj in list)
        {
            var button = func(obj);
            markup.AddButton(button);
            if (++index % columns != 0) 
                continue;
            
            markup.AddNewRow();
        }

        return markup;
    }
}