using Quest.TelegramBot.Interfaces;
using Quest.TelegramBot.Models;
using Telegram.Bot.Types;

namespace Quest.TelegramBot.Services;

public class UpdateParser : IUpdateParser
{
    public UpdateInfo GetInfo(Update telegramUpdate)
    {
        return telegramUpdate switch
        {
            {Message: { } message} => GetMessageInfo(message),
            {EditedMessage: { } message} => GetMessageInfo(message),
            {CallbackQuery: { } callbackQuery} => GetCallbackQueryInfo(callbackQuery),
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

        return new UpdateInfo(chatId, userMember);
    }

    private UpdateInfo GetCallbackQueryInfo(CallbackQuery callbackQuery)
    {
        var message = callbackQuery.Message;
        if (message != null)
            return GetMessageInfo(message);

        return new UpdateInfo();
    }

    private UpdateInfo GetInlineQueryInfo(InlineQuery inlineQuery) => new UpdateInfo();

    private UpdateInfo GetUnknownInfo() => new UpdateInfo();
}