using Telegram.Bot.Types.ReplyMarkups;

namespace Anopin.TelegramBot.Bot.Messaging;

/// <summary>
/// Преобразование <see cref="BotKeyboard"/> в Telegram inline-клавиатуру.
/// </summary>
public static class BotKeyboardTelegramExtensions
{
    public static InlineKeyboardMarkup? ToTelegramInlineKeyboard(this BotKeyboard? keyboard)
    {
        if (keyboard == null || keyboard.Rows.Count == 0)
            return null;

        IEnumerable<IEnumerable<InlineKeyboardButton>> rows = keyboard.Rows.Select(row =>
            row.Select(b => b switch
            {
                BotCallbackButton cb => InlineKeyboardButton.WithCallbackData(cb.Text, cb.CallbackData),
                BotUrlButton ub => InlineKeyboardButton.WithUrl(ub.Text, ub.Url),
                BotSwitchInlineQueryButton si => InlineKeyboardButton.WithSwitchInlineQuery(si.Text, si.Query),
                _ => throw new InvalidOperationException($"Unsupported button: {b.GetType().Name}")
            }));

        return new InlineKeyboardMarkup(rows);
    }
}
