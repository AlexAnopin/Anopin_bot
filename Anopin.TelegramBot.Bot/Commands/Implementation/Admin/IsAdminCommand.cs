using Anopin.TelegramBot.Bot.Commands.Interfaces;
using Anopin.TelegramBot.Database.Interfaces;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace Anopin.TelegramBot.Bot.Commands.Implementation.Admin;

public class IsAdminCommand(
    ITelegramBotClient botClient,
    IUserRepository userRepository) : IMessageCommand
{
    public async Task ExecuteFromMessage(Message message, CancellationToken cancellationToken)
    {
        long chatId = message.Chat.Id;
        var user = await userRepository.GetAsync(chatId);
        if (user == null || user.IsAdmin == false)
        {
            await botClient.SendTextMessageAsync(message.Chat, "Вы не админ", cancellationToken: cancellationToken);
        }
        else
        {
            await botClient.SendTextMessageAsync(message.Chat, "Вы админ", cancellationToken: cancellationToken);
        }
    }
}