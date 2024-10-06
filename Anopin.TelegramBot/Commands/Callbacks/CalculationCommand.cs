using System.Text.RegularExpressions;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Services.Interfaces;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace Anopin.TelegramBot.Commands;

// TODO добавить user pipeline, чтобы установить state
// для принятия сообщений.

// Например, userPipeline.SetListener(new DateFormatListener(тут даты))
// и потом в userPipeline слушать типа message как этот listener
public class CalculationCommand(
    long chatId,
    ITelegramBotClient telegramBot,
    ICalculationRepository calculationRepository,
    IMarkdownEscape escapeService)
    : ICallbackCommand
{
    public async Task Execute(CallbackQuery callback, CancellationToken cancellationToken = default)
    {
        var message = callback.Message;
        var callbackData = callback.Data;

        if (message == null || string.IsNullOrEmpty(callbackData))
            return;

        string pattern = @"(?<=:)(\d+)-(\d+)";

        Match match = Regex.Match(callbackData, pattern);

        if (!match.Success || match.Groups.Count < 2)
            return;

        var userId = long.Parse(match.Groups[1].Value);
        var calculationId = long.Parse(match.Groups[2].Value);

        var userBalance = await calculationRepository.GetBalanceForUserAndCalculation(
            userId, calculationId, cancellationToken);

        if (userBalance.Quota == 0)
        {
            var text = "\\*\\*ВНИМАНИЕ!\\*\\* У тебя закончились попытки";
            var reply = new InlineKeyboardMarkup()
                .AddButton("Назад", "start-message")
                .AddNewRow()
                .AddButton("Перейти к услугам", "list-services");

            await telegramBot.EditMessageTextAsync(chatId,
                message.MessageId,
                escapeService.EscapeMarkdown(text),
                ParseMode.MarkdownV2,
                replyMarkup: reply,
                cancellationToken: cancellationToken);
        }
        else
        {
            var text =
                $"\\*\\*ВНИМАНИЕ!\\*\\* Ты можешь воспользоваться этим расчётом еще {userBalance.Quota} раз(-а. -ов)" +
                $"\n\nФорма для ввода возраста: дд.мм.год";

            var reply = new InlineKeyboardMarkup()
                .AddButton("Назад", "start-message");


            await telegramBot.EditMessageTextAsync(chatId,
                message.MessageId,
                escapeService.EscapeMarkdown(text),
                ParseMode.MarkdownV2,
                replyMarkup: reply,
                cancellationToken: cancellationToken);
        }

        // TODO 1) Get user balance and generate text
        // TODO 1) Edit text message;
        // TODO 2) Edit reply message;
    }
}