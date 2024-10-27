using Telegram.Bot.Types;

namespace Anopin.TelegramBot.Bot.Services.Interfaces;

public interface IBotInfoHolder
{
    User? BotUser { get; set; }

    ChatFullInfo? ChannelInfo { get; set; }
    
    InputFile? InputFile { get; set; }
}