using Telegram.Bot.Types;

namespace Anopin.TelegramBot.Bot.Services.Interfaces;

public interface IBotInfoHolder
{
    User? BotUser { get; }

    ChatFullInfo? ChannelInfo { get; }

    string GroupName { get; }
}