using Anopin.TelegramBot.Database.Models;
using Telegram.Bot.Types.Enums;

namespace Anopin.TelegramBot.Database.Utilities;

public static class Extensions
{
    private static readonly Dictionary<MessageParse, ParseMode> ParseToParse = new()
    {
        [MessageParse.None] = ParseMode.None,
        [MessageParse.Html] = ParseMode.Html,
        [MessageParse.Markdown] = ParseMode.MarkdownV2,
    };

    public static ParseMode ToTelegramParseMode(this MessageParse parse) =>
        ParseToParse.GetValueOrDefault(parse, ParseMode.None);
}