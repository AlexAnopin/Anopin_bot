using Anopin.TelegramBot.Bot.Models;
using Anopin.TelegramBot.Bot.Services.Interfaces;
using Telegram.Bot.Types;

namespace Anopin.TelegramBot.Bot.Services;

public class UpdateParser : IUpdateParser
{
    public UpdateInfo? GetInfo(Update telegramUpdate)
    {
        return telegramUpdate switch
        {
            {Message: { } message} => GetMessageInfo(message),
            {CallbackQuery: { } callbackQuery} => GetCallbackQueryInfo(callbackQuery),

            // skip if message was edited
            // {EditedMessage: { } message} => GetMessageInfo(message),
            // skip other messages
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

    private UpdateInfo? GetCallbackQueryInfo(CallbackQuery callbackQuery)
    {
        // Message сообщения, которое отправил бот (у которого нажали кнопку)
        var message = callbackQuery.Message;
        return message == null ? null : GetMessageInfo(message);
    }

    private static UpdateInfo GetMessageInfo(Message message)
    {
        var chatId = message.Chat.Id;
        var userMember = message.Chat.Username;
        var userMessage = message.Text;
        var userLastname = message.Chat.LastName;
        var userFirstname = message.Chat.FirstName;
        var chatType = message.Chat.Type;

        return new UpdateInfo(chatId, userMember, userMessage, chatType, userFirstname, userLastname);
    }

    private static UpdateInfo? GetUnknownInfo() => null;
}