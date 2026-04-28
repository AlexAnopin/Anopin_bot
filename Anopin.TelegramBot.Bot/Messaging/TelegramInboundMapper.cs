using Anopin.TelegramBot.Bot.Messaging;
using Anopin.TelegramBot.Database.Models;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace Anopin.TelegramBot.Bot.Messaging;

public static class TelegramInboundMapper
{
    public static MessengerInboundMessage FromMessage(Message message) =>
        new()
        {
            Platform = MessengerPlatform.Telegram,
            MessengerChatId = message.Chat.Id,
            MessageId = message.MessageId,
            Text = message.Text,
            Username = message.Chat.Username,
            FirstName = message.Chat.FirstName,
            LastName = message.Chat.LastName,
            IsTextMessage = message.Type == MessageType.Text
        };

    public static MessengerInboundCallback FromCallback(CallbackQuery query)
    {
        var msg = query.Message!;
        return new MessengerInboundCallback
        {
            Platform = MessengerPlatform.Telegram,
            CallbackQueryId = query.Id,
            MessengerChatId = msg.Chat.Id,
            MessageId = msg.MessageId,
            Data = query.Data
        };
    }
}
