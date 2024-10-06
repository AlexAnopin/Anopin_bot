using Anopin.TelegramBot.Models;
using Telegram.Bot.Types;

namespace Anopin.TelegramBot.Interfaces;

public interface IUpdateParser
{
    UpdateInfo? GetInfo(Update telegramUpdate);
}