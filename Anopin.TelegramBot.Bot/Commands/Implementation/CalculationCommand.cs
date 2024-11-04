using System.Text.RegularExpressions;
using Anopin.TelegramBot.Bot.Commands.Interfaces;
using Anopin.TelegramBot.Bot.Factories.Interfaces;
using Anopin.TelegramBot.Bot.Services.CustomPipeline;
using Anopin.TelegramBot.Bot.Services.Interfaces;
using Anopin.TelegramBot.Bot.Utilities;
using Anopin.TelegramBot.Database.Interfaces;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace Anopin.TelegramBot.Bot.Commands.Implementation;

public class CalculationCommand(
    ITelegramBotClient telegramBot,
    ICalculationRepository calculationRepository,
    ICalculationHistoryRepository calculationHistoryRepository,
    IChatListenerFactory chatListenerFactory,
    IHttpClientFactory httpClientFactory,
    IMarkdownEscape escapeService) : ICallbackCommand
{
    // Can not execute as message (not enough data)
    public Task ExecuteFromMessage(Message message, CancellationToken cancellationToken) => Task.CompletedTask;

    public async Task ExecuteFromCallback(CallbackQuery callback, CancellationToken cancellationToken = default)
    {
        var message = callback.Message;
        var callbackData = callback.Data;

        if (message == null || string.IsNullOrEmpty(callbackData))
            return;

        string pattern = @"(?<=:)(\d+)";

        Match match = Regex.Match(callbackData, pattern);

        if (!match.Success)
            return;

        var userId = message.Chat.Id;
        var calculationId = long.Parse(match.Groups[1].Value);

        var userBalance = await calculationRepository.GetBalanceForUserAndCalculation(
            userId, calculationId, cancellationToken);

        if (userBalance.Quota == 0)
        {
            var text = "\\_\\_ВНИМАНИЕ!\\_\\_ У тебя закончились попытки";
            var reply = new InlineKeyboardMarkup()
                .AddButton("Назад", BotCommands.Start)
                .AddNewRow()
                .AddButton("Перейти к услугам", BotCommands.ListServices);

            await telegramBot.EditMessageTextAsync(message.Chat,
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
                .AddButton("Назад", BotCommands.Start);

            long chatId = message.Chat.Id;
            chatListenerFactory.SetListener(chatId, GetDateChatListener(calculationId));


            // TODO убрать фотку?
            
            if (message.Type == MessageType.Text)
            {
                await telegramBot.EditMessageTextAsync(message.Chat,
                    message.MessageId,
                    escapeService.EscapeMarkdown(text),
                    ParseMode.MarkdownV2,
                    replyMarkup: reply,
                    cancellationToken: cancellationToken);
            }
            else
            {
                await telegramBot.DeleteMessageAsync(message.Chat, message.MessageId, cancellationToken);
                await telegramBot.SendTextMessageAsync(message.Chat, escapeService.EscapeMarkdown(text),
                    parseMode: ParseMode.MarkdownV2, replyMarkup: reply, cancellationToken: cancellationToken);
            }
        }
    }

    private DateChatCustomPipeline GetDateChatListener(long calculation) =>
        new(telegramBot, calculationRepository, calculationHistoryRepository, httpClientFactory)
        {
            CalculationId = calculation
        };
}