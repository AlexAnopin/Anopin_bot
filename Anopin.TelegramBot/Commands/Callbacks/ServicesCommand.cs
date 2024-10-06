using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace Anopin.TelegramBot.Commands;

public class ServicesCommand(long chatId, ITelegramBotClient botClient) : ICallbackCommand
{
    public async Task Execute(CallbackQuery callback, CancellationToken cancellationToken = default)
    {
        var data = callback.Data;
        var message = callback.Message;
        if (message == null || string.IsNullOrEmpty(data))
            return;


        // TODO если в данных есть данные (например дата рождения), то выводить их новым сообщением
        // TODO иначе редактировать предыдущее
        var textMessage = "Популярные предложения, которые помогут тебе разобраться в себе:";
        var replyKeyboard = new InlineKeyboardMarkup()
            .AddButton("Совместимость")
            .AddButton("Годовой прогноз")
            .AddNewRow()
            .AddButton("Финансы")
            .AddButton("Отношения")
            .AddNewRow()
            .AddButton("Полный разбор")
            .AddButton("Детская матрица")
            .AddNewRow()
            .AddButton(InlineKeyboardButton.WithUrl("Связаться со мной", @"https://t.me/anopinacolada"))
            .AddNewRow()
            .AddButton("В начало", "start-message");

        await botClient.EditMessageTextAsync(chatId, message.MessageId, textMessage, replyMarkup: replyKeyboard,
            cancellationToken: cancellationToken);
    }
}