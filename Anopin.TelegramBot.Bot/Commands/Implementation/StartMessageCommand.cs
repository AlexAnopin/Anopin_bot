using Anopin.TelegramBot.Bot.Commands.Base;
using Anopin.TelegramBot.Bot.Factories.Interfaces;
using Anopin.TelegramBot.Bot.Utilities;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using File = System.IO.File;

namespace Anopin.TelegramBot.Bot.Commands.Implementation;

public class StartMessageCommand(
    ITelegramBotClient telegramBot,
    IChatListenerFactory chatListenerFactory) : CallbackCommandBase(telegramBot)
{
    protected override ParseMode ParseMode => ParseMode.Html;

    public override async Task ExecuteFromMessage(Message message, CancellationToken cancellationToken)
    {
        const string path = "./resources/start-photo.jpg";
        chatListenerFactory.ClearListener(message.Chat.Id);

        if (File.Exists(path))
        {
            await using var fileStream = File.OpenRead(path);
            var fileInfo = InputFile.FromStream(fileStream, "start-picture");

            string textMessage = await GetMessageText(message, cancellationToken);
            IReplyMarkup reply = await GetReplyMarkup(message, cancellationToken);

            await Bot.SendPhotoAsync(message.Chat, fileInfo, caption: textMessage, parseMode: ParseMode.Html,
                replyMarkup: reply,
                cancellationToken: cancellationToken);
        }
        else
        {
            await base.ExecuteFromMessage(message, cancellationToken);
        }
    }

    protected override async Task<string> GetMessageText(Message? data, CancellationToken cancellationToken)
    {
        var userName = string.Empty;

        if (data != null)
        {
            var user = await Bot.GetChatAsync(data.Chat, cancellationToken: cancellationToken);
            userName = user.FirstName ?? user.Username ?? string.Empty;
            chatListenerFactory.ClearListener(data.Chat.Id);
        }


        var textMessage = "Это бот нумеролога Анопиной Юлии. Меня зовут Эна.\n\n";
        if (!string.IsNullOrEmpty(userName))
            textMessage += $"{userName}, приветствую! ";

        textMessage += "С помощью кнопок в меню, выбери, что хочешь сделать: получить расчёт или перейти к услугам";
        textMessage +=
            "\n\n<b>Если у тебя пропало меню с кнопками, то его можно вызвать квадратной иконкой в поле, где писать сообщение. </b> ";
        textMessage +=
            "\n\nНажимая на кнопку в меню, вы соглашаетесь с Политикой конфиденциальности и публичной офертой. С ней можно также ознакомиться, нажав на кнопку ниже!";

        return textMessage;
    }

    protected override Task<IReplyMarkup> GetReplyMarkup(Message message,
        CancellationToken cancellationToken)
    {
        var keyboardReply = new ReplyKeyboardMarkup();
        keyboardReply.AddButton(new KeyboardButton(BotCommands.CalculationText))
            .AddNewRow()
            .AddButton(BotCommands.ListServicesText)
            .AddNewRow()
            .AddButton(BotCommands.PolicyText);

        keyboardReply.ResizeKeyboard = true;
        keyboardReply.IsPersistent = true;
        return Task.FromResult<IReplyMarkup>(keyboardReply);
    }
}