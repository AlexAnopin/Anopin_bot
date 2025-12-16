using System.Text.RegularExpressions;
using Anopin.TelegramBot.Bot.Commands.Interfaces;
using Anopin.TelegramBot.Bot.Factories.Interfaces;
using Anopin.TelegramBot.Bot.Services.CustomPipeline;
using Anopin.TelegramBot.Bot.Services.Interfaces;
using Anopin.TelegramBot.Bot.Utilities;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Anopin.TelegramBot.Matrix.Services.Interfaces;
using Anopin.TelegramBot.UseCases.Services.Interfaces;
using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace Anopin.TelegramBot.Bot.Commands.Implementation;

public class CalculationCommand(
    ITelegramBotClient telegramBot,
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
    // Can not execute as message (not enough data)
    public async Task ExecuteFromMessage(Message message, CancellationToken cancellationToken) =>
        await SendMessageOrEditIt(message, false, cancellationToken);

    public async Task ExecuteFromCallback(CallbackQuery callback, CancellationToken cancellationToken = default)
    {
        var message = callback.Message;
        var callbackData = callback.Data;

        if (message == null || string.IsNullOrEmpty(callbackData))
            return;

        string pattern = @"(?<=:)(\d+)";

        Match match = Regex.Match(callbackData, pattern);

        if (!match.Success)
        {
            await SendMessageOrEditIt(message, true, cancellationToken);
            return;
        }

        var userId = message.Chat.Id;
        var calculationId = long.Parse(match.Groups[1].Value);

        var userBalance = await balanceService.GetBalanceForUserAndCalculation(
            userId, calculationId, cancellationToken);

        if (userBalance.Quota == 0)
        {
            var text = "\\_\\_ВНИМАНИЕ!\\_\\_ У тебя закончились попытки";
            var reply = new InlineKeyboardMarkup()
                .AddButton("Назад", BotCommands.Calculation)
                .AddNewRow()
                .AddButton("Перейти к услугам", BotCommands.ListServices);

            await telegramBot.EditMessageText(message.Chat,
                message.MessageId,
                escapeService.EscapeMarkdown(text),
                ParseMode.MarkdownV2,
                replyMarkup: reply,
                cancellationToken: cancellationToken);
        }
        else
        {
            var text =
                $"ВНИМАНИЕ! Ты можешь воспользоваться этим расчётом еще {userBalance.Quota} раз(-а)" +
                $"\n\nФорма для ввода возраста: дд.мм.год";

            var reply = new InlineKeyboardMarkup()
                .AddButton("Назад", BotCommands.Calculation);


            long chatId = message.Chat.Id;
            chatListenerFactory.SetListener(chatId, GetDateChatListener(calculationId));

            if (message.Type == MessageType.Text)
            {
                await telegramBot.EditMessageText(message.Chat,
                    message.MessageId,
                    escapeService.EscapeMarkdown(text),
                    ParseMode.MarkdownV2,
                    replyMarkup: reply,
                    cancellationToken: cancellationToken);
            }
            else
            {
                await telegramBot.DeleteMessage(message.Chat, message.MessageId, cancellationToken);
                await telegramBot.SendMessage(message.Chat, escapeService.EscapeMarkdown(text),
                    parseMode: ParseMode.MarkdownV2, replyMarkup: reply, cancellationToken: cancellationToken);
            }
        }
    }

    private async Task SendMessageOrEditIt(Message message, bool tryEdit, CancellationToken cancellationToken)
    {
        var updateMessageChat = message.Chat;

        var user = new DbUser()
        {
            Id = updateMessageChat.Id,
            Username = updateMessageChat.Username,
            Firstname = updateMessageChat.FirstName ?? string.Empty,
            Lastname = updateMessageChat.LastName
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
            logger.LogError("USER CHAT ID: {id}, login `{login}`", updateMessageChat.Id, updateMessageChat.Username);

            var findUser = await userRepository.GetAsync(updateMessageChat.Id, cancellationToken);
            if (findUser != null)
                logger.LogError("USER FOUNDED: {user} {login}", findUser.Id, findUser.Username);
            else
                logger.LogError("USER NOT FOUND.");

            return;
        }


        var keyboardMarkup = calculations.CreateMarkup(columns: 1, func: userBalance =>
        {
            var buttonText = $"{userBalance.Calculation.Name} [x{userBalance.Quota}]";
            var buttonData = $"{BotCommands.Calculation}:{userBalance.CalculationId}";
            return InlineKeyboardButton.WithCallbackData(buttonText, buttonData);
        });

        var text = "Что хочешь расчитать в первую очередь?";


        if (tryEdit && message.Type == MessageType.Text)
        {
            await telegramBot.EditMessageText(message.Chat,
                message.MessageId,
                escapeService.EscapeMarkdown(text),
                ParseMode.MarkdownV2,
                replyMarkup: keyboardMarkup,
                cancellationToken: cancellationToken);
        }
        else
        {
            await telegramBot.SendMessage(message.Chat, text, replyMarkup: keyboardMarkup,
                cancellationToken: cancellationToken);
        }
    }


    private DateChatCustomPipeline GetDateChatListener(long calculation) =>
        new(telegramBot, userRepository, calculationRepository, calculationHistoryRepository, balanceService, matrixService)
        {
            CalculationId = calculation
        };
}