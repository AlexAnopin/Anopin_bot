using Telegram.Bot.Types;

namespace Anopin.TelegramBot.Bot.Services.Interfaces;

public interface IBotInfoSetter : IBotInfoHolder
{
    void SetBot(User botUser);

    void SetChannel(ChatFullInfo chatFullInfo);
}