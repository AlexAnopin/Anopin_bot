using Telegram.Bot.Types;

namespace Anopin.TelegramBot.Services.Interfaces;

public interface IBotInfoHolder
{
    User? BotUser { get; set; }

    ChatFullInfo? ChannelInfo { get; set; }
    
    InputFile? InputFile { get; set; }
}