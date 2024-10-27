using Anopin.TelegramBot.Bot.Models;
using Telegram.Bot.Types;

namespace Anopin.TelegramBot.Bot.Services.Interfaces;

public interface IUpdateParser
{
    UpdateInfo? GetInfo(Update telegramUpdate);
}