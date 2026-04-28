using Anopin.TelegramBot.Database.Models;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace Anopin.TelegramBot.Bot.Messaging;

public sealed class TelegramMessengerTransport(ITelegramBotClient client) : IMessengerTransport
{
    public MessengerPlatform Platform => MessengerPlatform.Telegram;

    public Task SendMessageAsync(long messengerChatId, string text, BotKeyboard? keyboard, BotParseMode parseMode,
        CancellationToken cancellationToken = default) =>
        client.SendMessage(
            messengerChatId,
            text,
            parseMode: ToTelegramParseMode(parseMode),
            replyMarkup: keyboard.ToTelegramInlineKeyboard(),
            cancellationToken: cancellationToken);

    public Task EditMessageTextAsync(long messengerChatId, int messageId, string text, BotKeyboard? keyboard,
        BotParseMode parseMode, CancellationToken cancellationToken = default) =>
        client.EditMessageText(
            messengerChatId,
            messageId,
            text,
            parseMode: ToTelegramParseMode(parseMode),
            replyMarkup: keyboard.ToTelegramInlineKeyboard(),
            cancellationToken: cancellationToken);

    public Task DeleteMessageAsync(long messengerChatId, int messageId, CancellationToken cancellationToken = default) =>
        client.DeleteMessage(messengerChatId, messageId, cancellationToken: cancellationToken);

    public Task AnswerCallbackQueryAsync(string callbackQueryId, CancellationToken cancellationToken = default) =>
        client.AnswerCallbackQuery(callbackQueryId, cancellationToken: cancellationToken);

    private static ParseMode ToTelegramParseMode(BotParseMode mode) =>
        mode switch
        {
            BotParseMode.None => ParseMode.None,
            BotParseMode.MarkdownV2 => ParseMode.MarkdownV2,
            BotParseMode.Html => ParseMode.Html,
            BotParseMode.Markdown => ParseMode.Markdown,
            _ => ParseMode.None
        };
}
