using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Anopin.TelegramBot.Bot.Commands.Interfaces;
using Anopin.TelegramBot.Database.Interfaces;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace Anopin.TelegramBot.Bot.Commands.Implementation;

[Obsolete("Dont use", true)]
public class TarotCommand(ITelegramBotClient bot, IUserRepository userRepository, IHttpClientFactory httpClientFactory)
    : IMessageCommand
{
    public async Task ExecuteFromMessage(Message message, CancellationToken cancellationToken)
    {
        long chatId = message.Chat.Id;

        if (string.IsNullOrEmpty(message.Text))
            return;

        var match = Regex.Match(message.Text, @"^/taro\s+(.*)");
        if (match.Success == false)
        {
            await bot.SendTextMessageAsync(chatId, "Задай свой вопрос с помощью команды `/taro *вопрос*`",
                parseMode: ParseMode.MarkdownV2, cancellationToken: cancellationToken);
        }
        else
        {
            var question = match.Groups[1].Value;
            var data = new
            {
                model = "taro",
                stream = true,
                prompt = question
            };

            var botMessage = await bot.SendTextMessageAsync(chatId, "Думаю...", cancellationToken: cancellationToken);

            var jsonContent = JsonSerializer.Serialize(data);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            using var client = httpClientFactory.CreateClient();

            using var response =
                await client.PostAsync("http://localhost:11434/api/generate", content, cancellationToken);
            response.EnsureSuccessStatusCode();

            var context = new StringBuilder();
            using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var reader = new StreamReader(stream);
            while (!reader.EndOfStream)
            {
                var line = await reader.ReadLineAsync(cancellationToken);
                if (!string.IsNullOrEmpty(line))
                {
                    var data2 = JsonSerializer.Deserialize<JsonElement>(line);
                    if (data2.TryGetProperty("response", out var responseProperty))
                    {
                        var responseText = responseProperty.GetString();
                        context.Append(responseText);
                    }

                    Console.WriteLine(data2);
                }
            }

            Console.WriteLine("---------------");
            Console.WriteLine(context.ToString());
            await bot.EditMessageTextAsync(chatId, botMessage.MessageId, context.ToString(),
                cancellationToken: cancellationToken);
        }
    }
}