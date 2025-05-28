using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Anopin.TelegramBot.Bot.Models;
using Anopin.TelegramBot.Bot.Services.Interfaces;
using Anopin.TelegramBot.Bot.Utilities;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace Anopin.TelegramBot.Bot.Services.CustomPipeline;

public class DateChatCustomPipeline(
    ITelegramBotClient botClient,
    ICalculationRepository calculationRepository,
    ICalculationHistoryRepository calculationHistoryRepository,
    IHttpClientFactory httpClientFactory) : IChatCustomPipeline
{
    private const string BaseUrl = "https://gorbulka.ru";
    private const string Api = "matrix/api/integration";

    public long CalculationId { get; set; }

    public async Task<CustomPipelineResult> ExecutePipeline(Message message, CancellationToken cancellationToken)
    {
        string date = message.Text.OrEmpty();

        var calculation = await calculationRepository.GetAsync(CalculationId);
        if (calculation == null)
            return new CustomPipelineResult(true, BotCommands.Calculation);


        int[] point = GetCalculationPoints(calculation);
        if (point.Length == 0)
            return new CustomPipelineResult(true, BotCommands.Calculation);

        var request = new RequestMessage()
        {
            Date = date,
            Points = point,
        };

        // TODO uncomment after rework
        // var history = await calculationHistoryRepository.AddAsync(new CalculationHistory()
        // {
        //     UserId = message.Chat.Id,
        //     CalculationId = CalculationId,
        //     Request = date,
        //     Response = null,
        //     CreatedAt = DateTime.UtcNow,
        //     UpdatedAt = DateTime.UtcNow,
        // });

        var waitMessage = await botClient.SendTextMessageAsync(message.Chat, "Подождите, уже рассчитываем...",
            cancellationToken: cancellationToken);

        try
        {
            using var client = httpClientFactory.CreateClient();
            client.BaseAddress = new Uri(BaseUrl);
            var response = await client.PostAsJsonAsync(Api, request, cancellationToken);
            response.EnsureSuccessStatusCode();

            var responseMessage = await response.Content
                .ReadFromJsonAsync<ResponseMessage>(cancellationToken: cancellationToken);


            if (string.IsNullOrEmpty(responseMessage?.Message))
                throw new Exception("Response message was null or empty");

            bool isExecuted = responseMessage.Message.IndexOf("формат", StringComparison.OrdinalIgnoreCase) < 0;
            string? nextCommand = isExecuted ? BotCommands.ListServices : null;


            if (isExecuted)
            {
                string textMessage = $"<b>{calculation.Name}</b>: Ближайший возраст {responseMessage.Message}";

                // history.UpdatedAt = DateTime.UtcNow;
                // history.Response = responseMessage.Message;
                // await calculationHistoryRepository.UpdateAsync(history);

                await calculationRepository.ReduceUserBalance(message.Chat.Id, CalculationId, cancellationToken);

                await botClient.SendTextMessageAsync(message.Chat, textMessage,
                    parseMode: ParseMode.Html,
                    cancellationToken: cancellationToken);
            }
            else
            {
                string textMessage = responseMessage.Message;
                await botClient.SendTextMessageAsync(message.Chat, textMessage, cancellationToken: cancellationToken);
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

            await botClient.SendTextMessageAsync(message.Chat,
                "Кажется, что-то пошло не так. Давай попробуем позже!",
                replyMarkup: reply,
                cancellationToken: cancellationToken);

            return new CustomPipelineResult(true, null);
        }
        finally
        {
            await botClient.DeleteMessageAsync(message.Chat, waitMessage.MessageId,
                cancellationToken: cancellationToken);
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


    [Serializable]
    public class RequestMessage
    {
        [JsonPropertyName("date")] public required string Date { get; set; }

        [JsonPropertyName("e")] public required int[] Points { get; set; }
    }

    [Serializable]
    public class ResponseMessage
    {
        [JsonPropertyName("message")] public required string Message { get; set; }
    }
}