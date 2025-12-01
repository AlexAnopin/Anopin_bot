using Anopin.TelegramBot.Bot.Commands.Interfaces;
using Anopin.TelegramBot.Database.Interfaces;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace Anopin.TelegramBot.Bot.Commands.Implementation.Admin;

public class ClearCalculationCommand(
    ITelegramBotClient botClient,
    IUserRepository userRepository,
    ICalculationRepository calculationRepository) : IMessageCommand
{
    public async Task ExecuteFromMessage(Message message, CancellationToken cancellationToken)
    {
        long chatId = message.Chat.Id;
        var user = await userRepository.GetAsync(chatId);
        if (user == null || user.IsAdmin == false)
            return;

        await calculationRepository.ResetUsersBalance(cancellationToken);
        await botClient.SendTextMessageAsync(message.Chat, "Обновлены попытки для всех.",
            cancellationToken: cancellationToken);
    }
}