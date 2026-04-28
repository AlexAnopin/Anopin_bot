using Anopin.TelegramBot.Bot.Commands.Base;
using Anopin.TelegramBot.Bot.Commands.Interfaces;
using Anopin.TelegramBot.Bot.Factories.Interfaces;
using Anopin.TelegramBot.Bot.Messaging;
using Anopin.TelegramBot.Bot.Utilities;
using Anopin.TelegramBot.Database.Models;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using File = System.IO.File;

namespace Anopin.TelegramBot.Bot.Commands.Implementation;

public class StartMessageCommand(
    ITelegramBotClient telegramBot,
    IChatListenerFactory chatListenerFactory) : CallbackCommandBase
{
    protected override BotParseMode ParseMode => BotParseMode.Html;

    public override async Task ExecuteFromMessage(MessengerDispatchContext ctx, MessengerInboundMessage message,
        CancellationToken cancellationToken)
    {
        chatListenerFactory.ClearListener(message.Platform, message.MessengerChatId);

        if (message.Platform != MessengerPlatform.Telegram)
        {
            var text = await GetMessageText(message, cancellationToken);
            var kb = await GetReplyMarkup(message, cancellationToken);
            await ctx.Transport.SendMessageAsync(message.MessengerChatId, text, kb, BotParseMode.Html,
                cancellationToken);
            return;
        }

        const string path = "./resources/start-photo.jpg";

        if (File.Exists(path))
        {
            await using var fileStream = File.OpenRead(path);
            var fileInfo = InputFile.FromStream(fileStream, "start-picture");

            string textMessage = await GetMessageText(message, cancellationToken);
            var reply = await GetTelegramReplyKeyboard();

            await telegramBot.SendPhoto(message.MessengerChatId, fileInfo, caption: textMessage,
                parseMode: Telegram.Bot.Types.Enums.ParseMode.Html,
                replyMarkup: reply,
                cancellationToken: cancellationToken);
        }
        else
        {
            await base.ExecuteFromMessage(ctx, message, cancellationToken);
        }
    }

    protected override async Task<string> GetMessageText(MessengerInboundMessage? data,
        CancellationToken cancellationToken)
    {
        var userName = string.Empty;

        if (data != null && data.Platform == MessengerPlatform.Telegram)
        {
            var user = await telegramBot.GetChat(data.MessengerChatId, cancellationToken: cancellationToken);
            userName = user.FirstName ?? user.Username ?? string.Empty;
            chatListenerFactory.ClearListener(data.Platform, data.MessengerChatId);
        }
        else if (data != null)
        {
            userName = data.FirstName ?? data.Username ?? string.Empty;
            chatListenerFactory.ClearListener(data.Platform, data.MessengerChatId);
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

    protected override ValueTask<BotKeyboard?> GetReplyMarkup(MessengerInboundMessage message,
        CancellationToken cancellationToken)
    {
        var kb = new BotKeyboard();
        kb.Add(new BotCallbackButton(BotCommands.CalculationText, BotCommands.Calculation));
        kb.NewRow();
        kb.Add(new BotCallbackButton(BotCommands.ListServicesText, BotCommands.ListServices));
        kb.NewRow();
        kb.Add(new BotCallbackButton(BotCommands.PolicyText, BotCommands.Policy));

        return new ValueTask<BotKeyboard?>(kb);
    }

    private static ValueTask<ReplyKeyboardMarkup> GetTelegramReplyKeyboard()
    {
        var keyboardReply = new ReplyKeyboardMarkup();
        keyboardReply.AddButton(new KeyboardButton(BotCommands.CalculationText))
            .AddNewRow()
            .AddButton(BotCommands.ListServicesText)
            .AddNewRow()
            .AddButton(BotCommands.PolicyText);

        keyboardReply.ResizeKeyboard = true;
        keyboardReply.IsPersistent = true;
        return new ValueTask<ReplyKeyboardMarkup>(keyboardReply);
    }
}
