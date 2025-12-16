namespace Anopin.TelegramBot.Bot.Services;

public sealed class BotOptions
{
    public const string Section = "BotOptions";
    public required string GroupName { get; set; }

    public required string Credentials { get; set; }
}