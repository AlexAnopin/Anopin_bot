using Anopin.TelegramBot.Bot.Services.Interfaces;
using Telegram.Bot.Types;

namespace Anopin.TelegramBot.Bot.Services;

public class BotInfo : IBotInfoHolder
{
    public User? BotUser { get; set; }
    public ChatFullInfo? ChannelInfo { get; set; }

    public InputFile? InputFile { get; set; }
}