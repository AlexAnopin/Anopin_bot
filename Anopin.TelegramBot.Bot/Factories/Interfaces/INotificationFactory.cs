using Anopin.TelegramBot.Bot.CustomElements.Interfaces;

namespace Anopin.TelegramBot.Bot.Factories.Interfaces;

public interface INotificationFactory
{
    ICustomElementCreator GetElementCreator(string customElementKey);
}