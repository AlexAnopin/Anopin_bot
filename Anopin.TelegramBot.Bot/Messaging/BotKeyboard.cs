namespace Anopin.TelegramBot.Bot.Messaging;

public abstract record BotButton(string Text);

public sealed record BotCallbackButton(string Text, string CallbackData) : BotButton(Text);

public sealed record BotUrlButton(string Text, string Url) : BotButton(Text);

/// <summary>Только Telegram (<see cref="InlineKeyboardButton.SwitchInlineQuery"/>).</summary>
public sealed record BotSwitchInlineQueryButton(string Text, string Query) : BotButton(Text);

/// <summary>
/// Платформо-agnostic inline-клавиатура.
/// </summary>
public sealed class BotKeyboard
{
    public List<List<BotButton>> Rows { get; } = new();

    public BotKeyboard Add(BotButton button)
    {
        if (Rows.Count == 0)
            Rows.Add(new List<BotButton>());
        Rows[^1].Add(button);
        return this;
    }

    public BotKeyboard NewRow()
    {
        Rows.Add(new List<BotButton>());
        return this;
    }

    public static BotKeyboard CreateMarkup<T>(IEnumerable<T> list, Func<T, BotButton> func, int columns = 2)
    {
        var markup = new BotKeyboard();
        var index = 0;
        foreach (var obj in list)
        {
            var button = func(obj);
            markup.Add(button);
            if (++index % columns != 0)
                continue;

            markup.NewRow();
        }

        return markup;
    }
}
