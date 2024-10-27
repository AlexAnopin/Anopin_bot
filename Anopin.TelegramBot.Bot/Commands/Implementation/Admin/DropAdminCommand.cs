using Anopin.TelegramBot.Bot.Commands.Interfaces;
using Anopin.TelegramBot.Bot.Utilities;
using Anopin.TelegramBot.Database.Interfaces;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace Anopin.TelegramBot.Bot.Commands.Implementation.Admin;

public class DropAdminCommand(
    ITelegramBotClient botClient,
    IUserRepository userRepository,
    ICalculationRepository calculationRepository) : IMessageCommand
{
    public async Task ExecuteFromMessage(Message message, CancellationToken cancellationToken)
    {
        var chatId = message.Chat.Id;

        var user = await userRepository.GetAsync(chatId);
        if (user == null || user.IsAdmin == false)
            return;


        string? textMessage = message.Text.OrEmpty();
        string[] splitMessage = textMessage.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (splitMessage.Length < 2)
            return;

        string userId = splitMessage[1];
        var findUser = await userRepository.FindUser(userId);

        if (findUser == null)
        {
            await botClient.SendTextMessageAsync(chatId, "Пользователь не найден",
                cancellationToken: cancellationToken);
            return;
        }

        int dropId = 0;
        if (splitMessage.Length == 3)
            int.TryParse(splitMessage[2], out dropId);


        if (dropId > 0)
            await calculationRepository.ResetUserBalance(findUser.Id, dropId, cancellationToken);
        else
            await calculationRepository.ResetUserBalance(findUser.Id, cancellationToken);
        
        await botClient.SendTextMessageAsync(chatId, "Выполнено.",
            cancellationToken: cancellationToken);
    }
}