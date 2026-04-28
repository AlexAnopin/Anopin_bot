using Anopin.TelegramBot.Bot.Models;
using Anopin.TelegramBot.Bot.Messaging;
using Anopin.TelegramBot.Bot.Services.Interfaces;
using Anopin.TelegramBot.Bot.Utilities;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Anopin.TelegramBot.Matrix.Models;
using Anopin.TelegramBot.Matrix.Services.Interfaces;
using Anopin.TelegramBot.UseCases.Services.Interfaces;

namespace Anopin.TelegramBot.Bot.Services.CustomPipeline;

public class DateChatCustomPipeline(
    IMessengerTransport transport,
    IUserRepository userRepository,
    ICalculationRepository calculationRepository,
    ICalculationHistoryRepository calculationHistoryRepository,
    IUserBalanceService balanceService,
    IMatrixService matrixService,
    long pipelineMessengerChatId,
    MessengerPlatform pipelinePlatform
) : IChatCustomPipeline
{
    public long CalculationId { get; init; }

    public async Task<CustomPipelineResult> ExecutePipeline(MessengerInboundMessage message,
        CancellationToken cancellationToken)
    {
        string date = message.Text.OrEmpty();

        var calculation = await calculationRepository.GetAsync(CalculationId, cancellationToken);
        if (calculation == null)
            return new CustomPipelineResult(true, BotCommands.Calculation);

        int[] point = GetCalculationPoints(calculation);
        if (point.Length == 0)
            return new CustomPipelineResult(true, BotCommands.Calculation);

        var request = new DateRequest(date, point);

        var dbUser = await userRepository.GetByMessengerAsync(pipelinePlatform, pipelineMessengerChatId,
            cancellationToken);
        if (dbUser == null)
            return new CustomPipelineResult(true, BotCommands.Calculation);

        var history = await calculationHistoryRepository.AddAsync(new CalculationHistory
        {
            UserId = dbUser.Id,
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
                var sb = new System.Text.StringBuilder();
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

                var user = await userRepository.GetByMessengerAsync(pipelinePlatform, pipelineMessengerChatId,
                    cancellationToken);

                if (user is { IsAdmin: false })
                    await balanceService.ReduceUserBalance(user.Id, CalculationId, cancellationToken);

                await transport.SendMessageAsync(pipelineMessengerChatId, sb.ToString(), null, BotParseMode.Html,
                    cancellationToken);
            }
            else
            {
                string textMessage = responseMessage;
                await transport.SendMessageAsync(pipelineMessengerChatId, textMessage, null, BotParseMode.None,
                    cancellationToken);
            }

            return new CustomPipelineResult(isExecuted, nextCommand);
        }
        catch (Exception ex)
        {
            Console.Write(ex);

            var reply = new BotKeyboard()
                .Add(new BotCallbackButton("Вернуться назад", BotCommands.Calculation))
                .NewRow()
                .Add(new BotCallbackButton("Посмотреть список услуг", BotCommands.ListServices));

            await transport.SendMessageAsync(pipelineMessengerChatId,
                "Кажется, что-то пошло не так. Давай попробуем позже!",
                reply,
                BotParseMode.None,
                cancellationToken);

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
