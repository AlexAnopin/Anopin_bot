using Anopin.TelegramBot.Bot.Commands.Interfaces;
using Anopin.TelegramBot.Database.Interfaces;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace Anopin.TelegramBot.Bot.Commands.Implementation.Admin;

public class OpenAdminPanelCommand(
    ITelegramBotClient botClient,
    IUserRepository userRepository) : IMessageCommand
{
    public async Task ExecuteFromMessage(Message message, CancellationToken cancellationToken)
    {
        long chatId = message.Chat.Id;
        var user = await userRepository.GetAsync(chatId);
        if (user == null || user.IsAdmin == false)
            return;


        // TODO link to admin panel
    }
}