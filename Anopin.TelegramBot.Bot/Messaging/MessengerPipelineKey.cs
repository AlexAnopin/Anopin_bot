using Anopin.TelegramBot.Database.Models;

namespace Anopin.TelegramBot.Bot.Messaging;

/// <summary>
/// Уникальный ключ диалога в конкретном мессенджере.
/// </summary>
public readonly record struct MessengerPipelineKey(MessengerPlatform Platform, long MessengerChatId);
