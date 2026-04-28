using Anopin.TelegramBot.Bot.Services.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace Anopin.TelegramBot.Bot.Messaging;

/// <summary>
/// Telegram: проверка подписки через Bot API. MAX: заглушка (нет эквивалента getChatMember для канала).
/// </summary>
public sealed class SubscriptionGateComposite(ITelegramBotClient telegramClient, IBotInfoHolder botInfoHolder)
    : ISubscriptionGate
{
    public Task<bool> IsChannelSubscriberAsync(MessengerPlatform platform, long messengerChatId,
        CancellationToken cancellationToken = default) =>
        platform switch
        {
            MessengerPlatform.Max => Task.FromResult(true),
            MessengerPlatform.Telegram => IsTelegramSubscriberAsync(messengerChatId, cancellationToken),
            _ => Task.FromResult(true)
        };

    private async Task<bool> IsTelegramSubscriberAsync(long messengerChatId, CancellationToken cancellationToken)
    {
        if (botInfoHolder.ChannelInfo == null)
            return true;

        var channelId = botInfoHolder.ChannelInfo.Id;
        ChatMember chatMember =
            await telegramClient.GetChatMember(channelId, messengerChatId, cancellationToken: cancellationToken);

        var status = chatMember.Status;
        return status is ChatMemberStatus.Administrator or ChatMemberStatus.Creator or ChatMemberStatus.Member;
    }
}
