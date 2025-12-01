using Telegram.Bot.Types.Enums;

namespace Anopin.TelegramBot.Bot.Models;

public record UpdateInfo(long ChatId, string? Username, string? Message, ChatType ChatType, string? Firstname, string? Lastname);