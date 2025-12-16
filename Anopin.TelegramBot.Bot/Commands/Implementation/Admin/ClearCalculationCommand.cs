using Anopin.TelegramBot.Bot.Commands.Interfaces;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.UseCases.Services.Interfaces;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace Anopin.TelegramBot.Bot.Commands.Implementation.Admin;

public class ClearCalculationCommand(
    ITelegramBotClient botClient,
    IUserRepository userRepository,
    IUserBalanceService balanceService
) : IMessageCommand
{
    public async Task ExecuteFromMessage(Message message, CancellationToken cancellationToken)
    {
        long chatId = message.Chat.Id;
        var user = await userRepository.GetAsync(chatId, cancellationToken);
        if (user == null || user.IsAdmin == false)
            return;

        await balanceService.ResetUsersBalance(cancellationToken);
        await botClient.SendMessage(message.Chat, "Обновлены попытки для всех.",
            cancellationToken: cancellationToken);
    }
}