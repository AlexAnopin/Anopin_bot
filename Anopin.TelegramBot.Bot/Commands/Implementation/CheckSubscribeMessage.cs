using Anopin.TelegramBot.Bot.Commands.Base;
using Anopin.TelegramBot.Bot.Utilities;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace Anopin.TelegramBot.Bot.Commands.Implementation;

public class CheckSubscribeMessage(ITelegramBotClient botClient) : CallbackCommandBase(botClient)
{
    protected override Task<string> GetMessageText(Message? data, CancellationToken cancellationToken)
    {
        const string textMessage = "Привет! давай для начала проверим твою подписку на мой канал";
        return Task.FromResult(textMessage);
    }

    protected override Task<IReplyMarkup> GetReplyMarkup(Message message, CancellationToken cancellationToken)
    {
        var reply = new InlineKeyboardMarkup()
            .AddButton(InlineKeyboardButton.WithUrl("Подписаться", "https://t.me/anopina_ms"))
            .AddNewRow()
            .AddButton("Проверить подписку", BotCommands.Start);
        
        return Task.FromResult<IReplyMarkup>(reply);
    }
}