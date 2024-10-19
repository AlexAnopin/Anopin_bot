using Anopin.TelegramBot.Commands.Interfaces;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Services.Interfaces;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace Anopin.TelegramBot.Commands.Implementation.Admin;

public class ScheduleAdminCommand(
    ITelegramBotClient botClient,
    IChatListenerFactory chatListenerFactory,
    IUserRepository userRepository) : IMessageCommand
{
    public async Task ExecuteFromMessage(Message message, CancellationToken cancellationToken)
    {
        long chatId = message.Chat.Id;
        var user = await userRepository.GetAsync(chatId);
        if (user == null || user.IsAdmin == false)
            return;
        
        
        
        
    }
}