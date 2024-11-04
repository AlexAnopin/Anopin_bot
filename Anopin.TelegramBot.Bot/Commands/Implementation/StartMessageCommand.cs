using Anopin.TelegramBot.Bot.Commands.Base;
using Anopin.TelegramBot.Bot.Factories.Interfaces;
using Anopin.TelegramBot.Bot.Services.Interfaces;
using Anopin.TelegramBot.Bot.Utilities;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;
using File = System.IO.File;

namespace Anopin.TelegramBot.Bot.Commands.Implementation;

public class StartMessageCommand(
    ITelegramBotClient telegramBot,
    IUserRepository userRepository,
    IChatListenerFactory chatListenerFactory,
    ICalculationRepository calculationRepository) : CallbackCommandBase(telegramBot)
{
    public override async Task ExecuteFromMessage(Message message, CancellationToken cancellationToken)
    {
        const string path = "./resources/start-photo.jpg";
        if (File.Exists(path))
        {
            await using var fileStream = File.OpenRead(path);
            var fileInfo = InputFile.FromStream(fileStream, "start-picture");

            await Bot.SendPhotoAsync(message.Chat, fileInfo, cancellationToken: cancellationToken);
        }

        chatListenerFactory.ClearListener(message.Chat.Id);
        await base.ExecuteFromMessage(message, cancellationToken);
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
        if (string.IsNullOrEmpty(userName))
            textMessage += "Что хочешь рассчитать в первую очередь?";
        else
            textMessage += $"{userName}, что хочешь рассчитать в первую очередь?";

        return textMessage;
    }

    protected override async Task<InlineKeyboardMarkup> GetReplyMarkup(Message message,
        CancellationToken cancellationToken)
    {
        var updateMessageChat = message.Chat;

        var user = new DbUser()
        {
            Id = updateMessageChat.Id,
            Username = updateMessageChat.Username,
            Firstname = updateMessageChat.FirstName ?? string.Empty,
            Lastname = updateMessageChat.LastName
        };


        var dbUser = await userRepository.GetOrCreateUserFromTgUser(user);
        var calculations = await calculationRepository.GetBalanceForUser(dbUser.Id, cancellationToken);

        var keyboardMarkup = calculations.CreateMarkup(func: userBalance =>
        {
            var buttonText = $"{userBalance.Calculation.Name} [x{userBalance.Quota}]";
            var buttonData = $"{BotCommands.Calculation}:{userBalance.CalculationId}";
            return InlineKeyboardButton.WithCallbackData(buttonText, buttonData);
        });

        keyboardMarkup.AddNewRow();
        keyboardMarkup.AddButton("Перейти к услугам", BotCommands.ListServices);

        return keyboardMarkup;
    }
}