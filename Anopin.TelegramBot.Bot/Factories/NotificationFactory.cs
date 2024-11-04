using Anopin.TelegramBot.Bot.CustomElements;
using Anopin.TelegramBot.Bot.CustomElements.Interfaces;
using Anopin.TelegramBot.Bot.Factories.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Anopin.TelegramBot.Bot.Factories;

public class NotificationFactory(IServiceProvider serviceProvider) : INotificationFactory
{
    private readonly Dictionary<string, Type> creators = new()
    {
        ["button-url"] = typeof(LinkButtonCustomElement),
        ["button-command"] = typeof(ButtonCustomElement),
    };


    public ICustomElementCreator GetElementCreator(string customElementKey)
    {
        if (creators.TryGetValue(customElementKey, out var type) == false)
            throw new ArgumentException($"Element with key {customElementKey} is not registered.");

        return (ICustomElementCreator) serviceProvider.GetRequiredService(type);
    }
}