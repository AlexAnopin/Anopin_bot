using Anopin.TelegramBot.Commands;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Services.Interfaces;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace Anopin.TelegramBot.Services;

public class UserPipeline(
    ITelegramBotClient telegramBot,
    long chatId,
    IUserRepository userRepository,
    ICalculationRepository calculationRepository,
    IMarkdownEscape markdownEscape,
    IBotInfoHolder botInfoHolder)
{

    private readonly Dictionary<string, ICallbackCommand> _callbackCommands = new()
    {
        ["calculation"] = new CalculationCommand(chatId, telegramBot, calculationRepository, markdownEscape),
        ["list-services"] = new ServicesCommand(chatId, telegramBot),
    };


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
            await SendStartMessage(updateMessage.Chat, cancellationToken: cancellationToken);
        }
    }

    private async Task ReceiveAsCallback(CallbackQuery callbackQuery, CancellationToken cancellationToken)
    {
        if (await CheckUserIsChatMember() == false)
        {
            await SendSubscribeMessage(callbackQuery.Message, cancellationToken);
            return;
        }


        var message = callbackQuery.Message;
        var callbackData = callbackQuery.Data;
        if (string.IsNullOrEmpty(callbackData))
            return;


        if (callbackData == "start-message" && message != null)
        {
            await SendStartMessage(message.Chat, message.MessageId, cancellationToken);
            return;
        }

        if (callbackData == "subscribe-message" && message != null)
        {
            await SendSubscribeCompleteMessage(message.Chat, cancellationToken);
            return;
        }


        var command = callbackData.Split(':', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
        if (string.IsNullOrEmpty(command))
            return;

        if (_callbackCommands.TryGetValue(command, out var executeCommand) == false)
            return;

        await executeCommand.Execute(callbackQuery, cancellationToken);
    }


    private async Task SendStartMessage(Chat updateMessageChat, int? messageId = null,
        CancellationToken cancellationToken = default)
    {
        if (await CheckUserIsChatMember() == false)
        {
            await SendSubscribeMessage(null, cancellationToken);
            return;
        }


        string message = "Это бот нумеролога Анопиной Юлии. Меня зовут Эна. Что хочешь рассчитать в первую очередь?";

        var user = new User()
        {
            Id = updateMessageChat.Id,
            Username = updateMessageChat.Username,
            FirstName = updateMessageChat.FirstName ?? string.Empty,
            LastName = updateMessageChat.LastName
        };


        var dbUser = await userRepository.GetOrCreateUserFromTgUser(user);
        var calculations = await calculationRepository.GetBalanceForUser(dbUser.Id, cancellationToken);

        var keyboardMarkup = new InlineKeyboardMarkup();
        for (var i = 0; i < calculations.Count; i++)
        {
            var userBalance = calculations[i];
            var buttonText = $"{userBalance.Calculation.Name} [x{userBalance.Quota}]";
            keyboardMarkup.AddButton(buttonText, $"calculation:{user.Id}-{userBalance.CalculationId}");
            if (i % 2 != 0)
                keyboardMarkup.AddNewRow();
        }

        keyboardMarkup.AddNewRow();
        keyboardMarkup.AddButton("Перейти к услугам", "list-services");

        if (messageId == null)
            await telegramBot.SendTextMessageAsync(chatId, message, replyMarkup: keyboardMarkup,
                cancellationToken: cancellationToken);
        else
            await telegramBot.EditMessageTextAsync(chatId,
                messageId.Value,
                message,
                replyMarkup: keyboardMarkup,
                cancellationToken: cancellationToken);
    }


    private async Task<bool> CheckUserIsChatMember()
    {
        // Проверка подписки
        var channelId = botInfoHolder.ChannelInfo.Id;
        ChatMember chatMember = await telegramBot.GetChatMemberAsync(channelId, chatId);

        var status = chatMember.Status;
        return status is ChatMemberStatus.Administrator or ChatMemberStatus.Creator or ChatMemberStatus.Member;
    }

    private async Task SendSubscribeCompleteMessage(Chat chat, CancellationToken cancellationToken)
    {
        var textMessage =
            "Вижу твою подписку, лови подарочек!\nДержи, этот гайд по талантам для тебя. Ты сможешь узнать свой потенциал, сильные стороны, которые помогут тебе в реализации.";

        var reply = new InlineKeyboardMarkup()
            .AddButton(InlineKeyboardButton.WithUrl("Перейти", "https://t.me/anopina_ms/96"));

        await telegramBot.SendTextMessageAsync(chatId, textMessage, replyMarkup: reply,
            cancellationToken: cancellationToken);

        await SendStartMessage(chat, cancellationToken: cancellationToken);
    }

    private async Task SendSubscribeMessage(Message? editedMessage, CancellationToken cancellationToken)
    {
        var textMessage = "Привет! давай для начала проверим твою подписку на мой канал";
        var reply = new InlineKeyboardMarkup()
            .AddButton(InlineKeyboardButton.WithUrl("Подписаться", "https://t.me/anopina_ms"))
            .AddNewRow()
            .AddButton("Проверить подписку", "subscribe-message");

        if (editedMessage == null)
            await telegramBot.SendTextMessageAsync(chatId, textMessage, replyMarkup: reply,
                cancellationToken: cancellationToken);
        else
            await telegramBot.EditMessageTextAsync(chatId, editedMessage.MessageId, textMessage, replyMarkup: reply,
                cancellationToken: cancellationToken);
    }
}