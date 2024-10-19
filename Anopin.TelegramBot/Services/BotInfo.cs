using Anopin.TelegramBot.Services.Interfaces;
using Telegram.Bot.Types;

namespace Anopin.TelegramBot.Services;

public class BotInfo : IBotInfoHolder
{
    public User? BotUser { get; set; }
    public ChatFullInfo? ChannelInfo { get; set; }

    public InputFile? InputFile { get; set; }
}