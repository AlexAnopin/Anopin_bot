using Anopin.TelegramBot.Commands.Base;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Utilities;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace Anopin.TelegramBot.Commands.Implementation;

public class StartMessageCommand(
    ITelegramBotClient telegramBot,
    IUserRepository userRepository,
    ICalculationRepository calculationRepository) : CallbackCommandBase(telegramBot)
{
    protected override Task<string> GetMessageText(string? data, CancellationToken cancellationToken)
    {
        const string textMessage = "Это бот нумеролога Анопиной Юлии. Меня зовут Эна. " +
                                   "Что хочешь рассчитать в первую очередь?";

        return Task.FromResult(textMessage);
    }

    protected override async Task<InlineKeyboardMarkup> GetReplyMarkup(Message message,
        CancellationToken cancellationToken)
    {
        var updateMessageChat = message.Chat;

        var user = new User()
        {
            Id = updateMessageChat.Id,
            Username = updateMessageChat.Username,
            FirstName = updateMessageChat.FirstName ?? string.Empty,
            LastName = updateMessageChat.LastName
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