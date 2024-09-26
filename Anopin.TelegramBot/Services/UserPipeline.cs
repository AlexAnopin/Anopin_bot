using Quest.TelegramBot.Models;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace Quest.TelegramBot.Services;

public class UserPipeline
{
    private readonly ITelegramBotClient _telegramBot;
    private readonly long _chatId;
    private int? _lastMessageId;

    public UserPipeline(ITelegramBotClient telegramBot, long chatId)
    {
        _telegramBot = telegramBot;
        _chatId = chatId;
    }

    public async Task ReceiveUpdate(Update update, CancellationToken cancellationToken)
    {
        if (update.Message is { } message)
            await ReceiveAsMessage(message, cancellationToken);
        else if (update.CallbackQuery is { } callbackQuery)
            await ReceiveAsCallback(callbackQuery, cancellationToken);
    }

    private async Task ReceiveAsMessage(Message updateMessage, CancellationToken cancellationToken)
    {
        var command = updateMessage.Text;
        if (command == "/start")
        {
            
        }
    }

    private async Task ReceiveAsCallback(CallbackQuery callbackQuery, CancellationToken cancellationToken)
    {
    }
}