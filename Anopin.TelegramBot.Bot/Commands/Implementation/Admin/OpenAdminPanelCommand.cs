using Anopin.TelegramBot.Bot.Commands.Interfaces;
using Anopin.TelegramBot.Database.Interfaces;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace Anopin.TelegramBot.Bot.Commands.Implementation.Admin;

public class OpenAdminPanelCommand(
    ITelegramBotClient botClient,
    IUserRepository userRepository
) : IMessageCommand
{
    public async Task ExecuteFromMessage(Message message, CancellationToken cancellationToken)
    {
        long chatId = message.Chat.Id;
        var user = await userRepository.GetAsync(chatId, cancellationToken);
        if (user == null || user.IsAdmin == false)
            return;

        var content =
            "Перед тем, как перейти по ссылке убедить, что <i>WireGuard</i> включён и установлено соединение:\n" +
            "<b>Status: </b> \u2705 Active.";

        var reply = new InlineKeyboardMarkup().AddButton(
            InlineKeyboardButton.WithUrl("Админ-панель", "http://backend-service.api:5000/"));

        await botClient.SendMessage(message.Chat, content, parseMode: ParseMode.Html, replyMarkup: reply,
            cancellationToken: cancellationToken);
    }
}