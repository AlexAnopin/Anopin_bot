using System.Text;
using Anopin.TelegramBot.Bot.Models;
using Anopin.TelegramBot.Bot.Services.Interfaces;
using Anopin.TelegramBot.Bot.Utilities;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Anopin.TelegramBot.Matrix.Models;
using Anopin.TelegramBot.Matrix.Services.Interfaces;
using Anopin.TelegramBot.UseCases.Services.Interfaces;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace Anopin.TelegramBot.Bot.Services.CustomPipeline;

public class DateChatCustomPipeline(
    ITelegramBotClient botClient,
    IUserRepository userRepository,
    ICalculationRepository calculationRepository,
    ICalculationHistoryRepository calculationHistoryRepository,
    IUserBalanceService balanceService,
    IMatrixService matrixService
) : IChatCustomPipeline
{
    public long CalculationId { get; init; }

    public async Task<CustomPipelineResult> ExecutePipeline(Message message, CancellationToken cancellationToken)
    {
        string date = message.Text.OrEmpty();

        var calculation = await calculationRepository.GetAsync(CalculationId, cancellationToken);
        if (calculation == null)
            return new CustomPipelineResult(true, BotCommands.Calculation);


        int[] point = GetCalculationPoints(calculation);
        if (point.Length == 0)
            return new CustomPipelineResult(true, BotCommands.Calculation);

        var request = new DateRequest(date, point);

        var history = await calculationHistoryRepository.AddAsync(new CalculationHistory()
        {
            UserId = message.Chat.Id,
            CalculationId = CalculationId,
            Request = date,
            Response = null,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        }, cancellationToken);

        try
        {
            (string? responseMessage, bool isError) = matrixService.CalculateNearEnergyPoint(request);

            if (string.IsNullOrEmpty(responseMessage) || isError)
                throw new Exception("Response message was null or empty");

            bool isExecuted = responseMessage.IndexOf("формат", StringComparison.OrdinalIgnoreCase) < 0;
            string? nextCommand = isExecuted ? BotCommands.ListServices : null;
            var calculationName = string.IsNullOrEmpty(calculation.AlternativeName) ? calculation.Name : calculation.AlternativeName;
            
            if (isExecuted)
            {
                var sb = new StringBuilder();
                sb.Append("<b>")
                    .Append(calculationName)
                    .Append("</b>: Ближайший возраст ")
                    .AppendLine(responseMessage);

                if (!string.IsNullOrEmpty(calculation.AfterMessage))
                    sb.AppendLine()
                        .AppendLine(calculation.AfterMessage);

                history.UpdatedAt = DateTime.UtcNow;
                history.Response = responseMessage;
                await calculationHistoryRepository.UpdateAsync(history, cancellationToken);
                var user = await userRepository.GetAsync(message.Chat.Id, cancellationToken);

                if (user is {IsAdmin: false})
                {
                    await balanceService.ReduceUserBalance(message.Chat.Id, CalculationId, cancellationToken);
                }

                await botClient.SendMessage(message.Chat, sb.ToString(),
                    parseMode: ParseMode.Html,
                    cancellationToken: cancellationToken);
            }
            else
            {
                string textMessage = responseMessage;
                await botClient.SendMessage(message.Chat, textMessage, cancellationToken: cancellationToken);
            }

            return new CustomPipelineResult(isExecuted, nextCommand);
        }
        catch (Exception ex)
        {
            Console.Write(ex);

            var reply = new InlineKeyboardMarkup()
                .AddButton("Вернуться назад", BotCommands.Calculation)
                .AddNewRow()
                .AddButton("Посмотреть список услуг", BotCommands.ListServices);

            await botClient.SendMessage(message.Chat,
                "Кажется, что-то пошло не так. Давай попробуем позже!",
                replyMarkup: reply,
                cancellationToken: cancellationToken);

            return new CustomPipelineResult(true, null);
        }
    }

    private static int[] GetCalculationPoints(Calculation calculation)
    {
        try
        {
            var pointsAsString = calculation.CalculationNumbers;

            return pointsAsString
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToArray();
        }
        catch (Exception)
        {
            return Array.Empty<int>();
        }
    }
}