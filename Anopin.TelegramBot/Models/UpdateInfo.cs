using Quest.TelegramBot.Interfaces;

namespace Quest.TelegramBot.Models;

public readonly struct UpdateInfo(long chatId, string? username)
{
    public long ChatId { get; } = chatId;
    public string? Username { get; } = username;
}