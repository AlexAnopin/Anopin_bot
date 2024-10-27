namespace Anopin.TelegramBot.Bot.Utilities;

public static class StringExtensions
{
    public static string OrEmpty(this string? str) => string.IsNullOrEmpty(str) ? string.Empty : str;
}