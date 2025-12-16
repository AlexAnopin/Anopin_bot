using Anopin.TelegramBot.Bot.Commands.Base;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace Anopin.TelegramBot.Bot.Commands.Implementation;

public class SendSubscribeMessage(ITelegramBotClient botClient) : CallbackCommandBase(botClient)
{
    protected override Task<string> GetMessageText(Message? data, CancellationToken cancellationToken)
    {
        const string textMessage = "Вижу твою подписку, лови подарочек!\nДержи, этот гайд по талантам для тебя. " +
                                   "Ты сможешь узнать свой потенциал, сильные стороны, которые помогут тебе в реализации.";
        return Task.FromResult(textMessage);
    }

    protected override ValueTask<ReplyMarkup> GetReplyMarkup(Message message, CancellationToken cancellationToken)
    {
        var reply = new InlineKeyboardMarkup()
            .AddButton(InlineKeyboardButton.WithUrl("Перейти", "https://t.me/anopina_ms/96"));

        return new ValueTask<ReplyMarkup>(reply);
    }
}