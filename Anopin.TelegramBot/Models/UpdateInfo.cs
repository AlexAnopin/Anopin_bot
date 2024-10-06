using Telegram.Bot.Types.Enums;

namespace Anopin.TelegramBot.Models;

public record UpdateInfo(long ChatId, string? Username, string? Message, ChatType ChatType);