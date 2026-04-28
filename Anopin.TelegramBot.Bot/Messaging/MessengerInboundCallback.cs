using Anopin.TelegramBot.Database.Models;

namespace Anopin.TelegramBot.Bot.Messaging;

public sealed class MessengerInboundCallback
{
    public required MessengerPlatform Platform { get; init; }
    public required string CallbackQueryId { get; init; }
    public required long MessengerChatId { get; init; }
    public required int MessageId { get; init; }
    public required string? Data { get; init; }
}
