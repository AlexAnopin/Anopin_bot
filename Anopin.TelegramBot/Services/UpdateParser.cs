using Anopin.TelegramBot.Interfaces;
using Anopin.TelegramBot.Models;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace Anopin.TelegramBot.Services;

public class UpdateParser : IUpdateParser
{
    public UpdateInfo? GetInfo(Update telegramUpdate)
    {
        return telegramUpdate switch
        {
            {Message: { } message} => GetMessageInfo(message),
            {CallbackQuery: { } callbackQuery} => GetCallbackQueryInfo(callbackQuery),

            // TODO skip if message was edited
            // {EditedMessage: { } message} => GetMessageInfo(message),

            
            // {InlineQuery: { } inlineQuery} => InlineQuery(inlineQuery),
            // {ChosenInlineResult: { } chosenInlineResult} => OnChosenInlineResult(chosenInlineResult),
            // {Poll: { } poll} => OnPoll(poll),
            // {PollAnswer: { } pollAnswer} => OnPollAnswer(pollAnswer),
            // UpdateType.ChannelPost:
            // UpdateType.EditedChannelPost:
            // UpdateType.ShippingQuery:
            // UpdateType.PreCheckoutQuery:
            _ => GetUnknownInfo()
        };
    }

    private UpdateInfo GetMessageInfo(Message message)
    {
        var chatId = message.Chat.Id;
        var userMember = message.Chat.Username;
        var userMessage = message.Text;

        return new UpdateInfo(chatId, userMember, userMessage, message.Chat.Type);
    }

    private UpdateInfo? GetCallbackQueryInfo(CallbackQuery callbackQuery)
    {
        // Message сообщения, которое отправил бот (у которого нажали кнопку)
        var message = callbackQuery.Message;
        return message == null ? null : GetMessageInfo(message);
    }

    private UpdateInfo? GetUnknownInfo() => null;
}