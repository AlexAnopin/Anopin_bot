namespace Anopin.TelegramBot.Bot.Messaging;

/// <summary>
/// Режим форматирования текста (общий для Telegram и MAX).
/// </summary>
public enum BotParseMode
{
    None,
    MarkdownV2,
    Html,
    /// <summary>Markdown по правилам MAX API.</summary>
    Markdown
}
