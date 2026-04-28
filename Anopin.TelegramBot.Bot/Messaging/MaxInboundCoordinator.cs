using System.Text.Json;
using Anopin.TelegramBot.Bot.Factories.Interfaces;
using Anopin.TelegramBot.Bot.Messaging;
using Anopin.TelegramBot.Bot.Services;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Anopin.TelegramBot.Bot.Messaging;

/// <summary>
/// Обрабатывает входящие события MAX (polling/webhook) тем же конвейером команд, что и Telegram.
/// </summary>
public sealed class MaxInboundCoordinator(
    IUserRepository userRepository,
    ICommandFactory commandFactory,
    IChatListenerFactory chatListenerFactory,
    IServiceProvider serviceProvider,
    ILogger<MaxInboundCoordinator> logger)
{
    public async Task HandleUpdateJsonAsync(string json, CancellationToken cancellationToken = default)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        if (root.ValueKind == JsonValueKind.Array)
        {
            foreach (var el in root.EnumerateArray())
                await HandleSingleUpdateAsync(el, cancellationToken);
            return;
        }

        if (root.TryGetProperty("updates", out var updates) && updates.ValueKind == JsonValueKind.Array)
        {
            foreach (var el in updates.EnumerateArray())
                await HandleSingleUpdateAsync(el, cancellationToken);
            return;
        }

        await HandleSingleUpdateAsync(root, cancellationToken);
    }

    private async Task HandleSingleUpdateAsync(JsonElement update, CancellationToken cancellationToken)
    {
        var updateType = update.TryGetProperty("update_type", out var ut) ? ut.GetString() : null;

        try
        {
            if (updateType == "message_created")
            {
                var inbound = TryMapMessage(update);
                if (inbound != null)
                    await DispatchMessageAsync(inbound, cancellationToken);
                return;
            }

            if (updateType == "message_callback")
            {
                var cb = TryMapCallback(update);
                if (cb != null)
                    await DispatchCallbackAsync(cb, cancellationToken);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "MAX update handling failed ({type})", updateType);
        }
    }

    private async Task DispatchMessageAsync(MessengerInboundMessage msg, CancellationToken cancellationToken)
    {
        await SyncUserAsync(msg, cancellationToken);

        var dispatchContext = new MessengerDispatchContext(
            serviceProvider.GetRequiredService<MaxMessengerTransport>(),
            serviceProvider.GetRequiredService<ISubscriptionGate>());

        var key = new MessengerPipelineKey(msg.Platform, msg.MessengerChatId);
        var pipeline = new UserPipeline(key, commandFactory, chatListenerFactory);
        await pipeline.HandleInboundMessageAsync(dispatchContext, msg, cancellationToken);
    }

    private async Task DispatchCallbackAsync(MessengerInboundCallback cb, CancellationToken cancellationToken)
    {
        await SyncUserAsync(cb, cancellationToken);

        var dispatchContext = new MessengerDispatchContext(
            serviceProvider.GetRequiredService<MaxMessengerTransport>(),
            serviceProvider.GetRequiredService<ISubscriptionGate>());

        var key = new MessengerPipelineKey(cb.Platform, cb.MessengerChatId);
        var pipeline = new UserPipeline(key, commandFactory, chatListenerFactory);
        await pipeline.HandleInboundCallbackAsync(dispatchContext, cb, cancellationToken);
    }

    private async Task SyncUserAsync(MessengerInboundMessage msg, CancellationToken cancellationToken)
    {
        var existing = await userRepository.GetByMessengerAsync(msg.Platform, msg.MessengerChatId, cancellationToken);
        if (existing == null)
            return;

        existing.LastMessage = DateTime.UtcNow;
        existing.Firstname = msg.FirstName ?? existing.Firstname;
        existing.Lastname = msg.LastName ?? existing.Lastname;
        existing.Username = msg.Username ?? existing.Username;
        await userRepository.UpdateAsync(existing, cancellationToken);
    }

    private async Task SyncUserAsync(MessengerInboundCallback cb, CancellationToken cancellationToken)
    {
        var existing = await userRepository.GetByMessengerAsync(cb.Platform, cb.MessengerChatId, cancellationToken);
        if (existing == null)
            return;

        existing.LastMessage = DateTime.UtcNow;
        await userRepository.UpdateAsync(existing, cancellationToken);
    }

    private static MessengerInboundMessage? TryMapMessage(JsonElement update)
    {
        if (!update.TryGetProperty("message", out var message))
            return null;

        long userId = 0;
        if (message.TryGetProperty("sender", out var sender))
            userId = TryReadUserId(sender);
        if (userId == 0 && message.TryGetProperty("recipient", out var recipient))
            userId = TryReadUserId(recipient);

        if (userId == 0)
            return null;

        string? text = null;
        if (message.TryGetProperty("body", out var body))
        {
            if (body.TryGetProperty("text", out var txt))
                text = txt.GetString();
            else if (body.TryGetProperty("message", out var nestedMsg) &&
                     nestedMsg.TryGetProperty("text", out var nt))
                text = nt.GetString();
        }

        var mid = 0;
        if (message.TryGetProperty("body", out var b2) && b2.TryGetProperty("mid", out var midEl))
            mid = midEl.TryGetInt32(out var i) ? i : Math.Abs(midEl.GetString()?.GetHashCode() ?? 0);

        return new MessengerInboundMessage
        {
            Platform = MessengerPlatform.Max,
            MessengerChatId = userId,
            MessageId = mid,
            Text = text,
            Username = null,
            FirstName = null,
            LastName = null,
            IsTextMessage = true
        };
    }

    private static MessengerInboundCallback? TryMapCallback(JsonElement update)
    {
        if (!update.TryGetProperty("callback", out var callback))
            return null;

        var callbackId = callback.TryGetProperty("callback_id", out var cid)
            ? cid.GetString() ?? string.Empty
            : string.Empty;

        var payload = callback.TryGetProperty("payload", out var pl) ? pl.GetString() : null;

        long userId = 0;
        if (callback.TryGetProperty("user", out var user))
            userId = TryReadUserId(user);

        var mid = 0;
        if (callback.TryGetProperty("message", out var msg) &&
            msg.TryGetProperty("body", out var body) &&
            body.TryGetProperty("mid", out var midEl))
            mid = midEl.TryGetInt32(out var i) ? i : Math.Abs(midEl.GetString()?.GetHashCode() ?? 0);

        if (userId == 0 || string.IsNullOrEmpty(callbackId))
            return null;

        return new MessengerInboundCallback
        {
            Platform = MessengerPlatform.Max,
            CallbackQueryId = callbackId,
            MessengerChatId = userId,
            MessageId = mid,
            Data = payload
        };
    }

    private static long TryReadUserId(JsonElement userOrRecipient)
    {
        if (userOrRecipient.TryGetProperty("user_id", out var uid))
            return uid.TryGetInt64(out var l) ? l : 0;

        if (userOrRecipient.TryGetProperty("userId", out var uid2))
            return uid2.TryGetInt64(out var l2) ? l2 : 0;

        return 0;
    }
}
