using System.Text.RegularExpressions;
using Anopin.TelegramBot.Bot.Commands.Interfaces;
using Anopin.TelegramBot.Bot.Factories.Interfaces;
using Anopin.TelegramBot.Bot.Messaging;
using Anopin.TelegramBot.Bot.Services.CustomPipeline;
using Anopin.TelegramBot.Bot.Services.Interfaces;
using Anopin.TelegramBot.Bot.Utilities;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Anopin.TelegramBot.Matrix.Services.Interfaces;
using Anopin.TelegramBot.UseCases.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace Anopin.TelegramBot.Bot.Commands.Implementation;

public class CalculationCommand(
    IUserRepository userRepository,
    ICalculationRepository calculationRepository,
    ICalculationHistoryRepository calculationHistoryRepository,
    ILogger<ICallbackCommand> logger,
    IChatListenerFactory chatListenerFactory,
    IMatrixService matrixService,
    IUserBalanceService balanceService,
    IUserService userService,
    IMarkdownEscape escapeService) : ICallbackCommand
{
    public async Task ExecuteFromMessage(MessengerDispatchContext ctx, MessengerInboundMessage message,
        CancellationToken cancellationToken) =>
        await SendMessageOrEditIt(ctx, message, false, cancellationToken);

    public async Task ExecuteFromCallback(MessengerDispatchContext ctx, MessengerInboundCallback callback,
        CancellationToken cancellationToken = default)
    {
        var callbackData = callback.Data;

        if (string.IsNullOrEmpty(callbackData))
            return;

        string pattern = @"(?<=:)(\d+)";

        Match match = Regex.Match(callbackData, pattern);

        if (!match.Success)
        {
            await SendMessageOrEditIt(ctx, ToInbound(callback), true, cancellationToken);
            return;
        }

        var messengerChatId = callback.MessengerChatId;
        var calculationId = long.Parse(match.Groups[1].Value);

        var userBalance = await balanceService.GetBalanceForUserAndCalculation(
            await ResolveDbUserIdAsync(ctx, messengerChatId, callback.Platform, cancellationToken),
            calculationId, cancellationToken);

        if (userBalance.Quota == 0)
        {
            var text = "\\_\\_ВНИМАНИЕ!\\_\\_ У тебя закончились попытки";
            var reply = new BotKeyboard()
                .Add(new BotCallbackButton("Назад", BotCommands.Calculation))
                .NewRow()
                .Add(new BotCallbackButton("Перейти к услугам", BotCommands.ListServices));

            await ctx.Transport.EditMessageTextAsync(messengerChatId, callback.MessageId,
                escapeService.EscapeMarkdown(text),
                reply,
                BotParseMode.MarkdownV2,
                cancellationToken);
        }
        else
        {
            var text =
                $"ВНИМАНИЕ! Ты можешь воспользоваться этим расчётом еще {userBalance.Quota} раз(-а)" +
                $"\n\nФорма для ввода возраста: дд.мм.год";

            var reply = new BotKeyboard()
                .Add(new BotCallbackButton("Назад", BotCommands.Calculation));

            chatListenerFactory.SetListener(callback.Platform, messengerChatId,
                GetDateChatListener(ctx.Transport, messengerChatId, callback.Platform, calculationId));

            var inbound = ToInbound(callback);

            if (inbound.IsTextMessage)
            {
                await ctx.Transport.EditMessageTextAsync(messengerChatId, callback.MessageId,
                    escapeService.EscapeMarkdown(text),
                    reply,
                    BotParseMode.MarkdownV2,
                    cancellationToken);
            }
            else
            {
                await ctx.Transport.DeleteMessageAsync(messengerChatId, callback.MessageId, cancellationToken);
                await ctx.Transport.SendMessageAsync(messengerChatId, escapeService.EscapeMarkdown(text), reply,
                    BotParseMode.MarkdownV2, cancellationToken);
            }
        }
    }

    private static MessengerInboundMessage ToInbound(MessengerInboundCallback callback) =>
        new()
        {
            Platform = callback.Platform,
            MessengerChatId = callback.MessengerChatId,
            MessageId = callback.MessageId,
            Text = null,
            Username = null,
            FirstName = null,
            LastName = null,
            IsTextMessage = true
        };

    private async Task<long> ResolveDbUserIdAsync(MessengerDispatchContext ctx, long messengerChatId,
        MessengerPlatform platform, CancellationToken cancellationToken)
    {
        var dbUser = await userRepository.GetByMessengerAsync(platform, messengerChatId, cancellationToken);
        if (dbUser != null)
            return dbUser.Id;

        var stub = new DbUser
        {
            MessengerPlatform = platform,
            MessengerChatId = messengerChatId
        };
        var created = await userService.GetOrCreateUserFromTgUser(stub, cancellationToken);
        return created.Id;
    }

    private async Task SendMessageOrEditIt(MessengerDispatchContext ctx, MessengerInboundMessage message, bool tryEdit,
        CancellationToken cancellationToken)
    {
        var updateMessageChatId = message.MessengerChatId;

        var user = new DbUser
        {
            MessengerPlatform = message.Platform,
            MessengerChatId = updateMessageChatId,
            Username = message.Username,
            Firstname = message.FirstName ?? string.Empty,
            Lastname = message.LastName
        };

        IList<UserCalculationBalance> calculations;
        try
        {
            var dbUser = await userService.GetOrCreateUserFromTgUser(user, cancellationToken);
            calculations = await balanceService.GetBalanceForUser(dbUser.Id, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error when get or create user");
            logger.LogError("USER CHAT ID: {id}, login `{login}`", updateMessageChatId, message.Username);

            var findUser = await userRepository.GetByMessengerAsync(message.Platform, updateMessageChatId,
                cancellationToken);
            if (findUser != null)
                logger.LogError("USER FOUNDED: {user} {login}", findUser.Id, findUser.Username);
            else
                logger.LogError("USER NOT FOUND.");

            return;
        }

        var keyboardMarkup = BotKeyboard.CreateMarkup(calculations, userBalance =>
        {
            var buttonText = $"{userBalance.Calculation.Name} [x{userBalance.Quota}]";
            var buttonData = $"{BotCommands.Calculation}:{userBalance.CalculationId}";
            return new BotCallbackButton(buttonText, buttonData);
        }, columns: 1);

        var text = "Что хочешь расчитать в первую очередь?";

        if (tryEdit && message.IsTextMessage)
        {
            await ctx.Transport.EditMessageTextAsync(updateMessageChatId, message.MessageId,
                escapeService.EscapeMarkdown(text),
                keyboardMarkup,
                BotParseMode.MarkdownV2,
                cancellationToken);
        }
        else
        {
            await ctx.Transport.SendMessageAsync(updateMessageChatId, text, keyboardMarkup, BotParseMode.None,
                cancellationToken);
        }
    }

    private DateChatCustomPipeline GetDateChatListener(IMessengerTransport transport, long messengerChatId,
        MessengerPlatform platform, long calculation) =>
        new(transport, userRepository, calculationRepository, calculationHistoryRepository, balanceService,
            matrixService, messengerChatId, platform)
        {
            CalculationId = calculation
        };
}
