using Quest.TelegramBot.Models;
using Telegram.Bot.Types;

namespace Quest.TelegramBot.Interfaces;

public interface IUpdateParser
{
    UpdateInfo GetInfo(Update telegramUpdate);
}