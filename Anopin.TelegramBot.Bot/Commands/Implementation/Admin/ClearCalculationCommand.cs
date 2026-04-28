using Anopin.TelegramBot.Bot.Commands.Interfaces;
using Anopin.TelegramBot.Bot.Messaging;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.UseCases.Services.Interfaces;

namespace Anopin.TelegramBot.Bot.Commands.Implementation.Admin;

public class ClearCalculationCommand(
    IUserRepository userRepository,
    IUserBalanceService balanceService
) : IMessageCommand
{
    public async Task ExecuteFromMessage(MessengerDispatchContext ctx, MessengerInboundMessage message,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByMessengerAsync(message.Platform, message.MessengerChatId,
            cancellationToken);
        if (user is not { IsAdmin: true })
            return;

        await balanceService.ResetUsersBalance(cancellationToken);
        await ctx.Transport.SendMessageAsync(message.MessengerChatId, "Обновлены попытки для всех.", null,
            BotParseMode.None, cancellationToken);
    }
}
