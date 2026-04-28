using Anopin.TelegramBot.Database.Models;
using Telegram.Bot.Types.Enums;

namespace Anopin.TelegramBot.Bot.Models;

public record UpdateInfo(
    MessengerPlatform Platform,
    long ChatId,
    string? Username,
    string? Message,
    ChatType ChatType,
    string? Firstname,
    string? Lastname);
