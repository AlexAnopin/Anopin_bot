using Anopin.TelegramBot.Database.Models;

namespace Anopin.TelegramBot.Bot.Messaging;

/// <summary>
/// Входящее сообщение пользователя (единый контракт для Telegram и MAX).
/// </summary>
public sealed class MessengerInboundMessage
{
    public required MessengerPlatform Platform { get; init; }
    public required long MessengerChatId { get; init; }
    public required int MessageId { get; init; }
    public string? Text { get; init; }
    public string? Username { get; init; }
    public string? FirstName { get; init; }
    public string? LastName { get; init; }

    /// <summary>
    /// Для Telegram: редактирование текста возможно только если сообщение было текстовым.
    /// </summary>
    public bool IsTextMessage { get; init; } = true;
}
