using System.Text.RegularExpressions;
using Anopin.TelegramBot.Bot.Commands.Interfaces;
using Anopin.TelegramBot.Database.Interfaces;
using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Types;

namespace Anopin.TelegramBot.Bot.Commands.Implementation.Admin;

public class NotificationCommand(
    ITelegramBotClient botClient,
    IUserRepository userRepository,
    ILogger<IMessageCommand> logger) : IMessageCommand
{
    private static bool isExecuted = false;

    private readonly SemaphoreSlim _semaphoreSlim = new SemaphoreSlim(20, 20);

    public async Task ExecuteFromMessage(Message message, CancellationToken cancellationToken)
    {
        long chatId = message.Chat.Id;
        var user = await userRepository.GetAsync(chatId);
        if (user == null || user.IsAdmin == false)
            return;


        var text = message.Text;
        if (string.IsNullOrEmpty(text))
            return;

        if (isExecuted)
        {
            await botClient.SendTextMessageAsync(message.Chat, "Уже идет рассылка.",
                cancellationToken: cancellationToken);
            return;
        }

        var tasks = new List<Task>();
        var pattern = @"/send\s+(.+)";
        var match = Regex.Match(text, pattern);
        if (!match.Success)
            return;

        string result = match.Groups[1].Value;
        var users = await userRepository.GetAsync();
        foreach (var dbUser in users)
        {
            tasks.Add(SendMessageToUser(dbUser.Id, result));
            await Task.Delay(10, cancellationToken);
        }

        await Task.WhenAll(tasks);

        var completed = tasks.Count(x => x.IsCompletedSuccessfully);
        var faulted = tasks.Count(x => x.IsFaulted);
        var count = tasks.Count;
        await botClient.SendTextMessageAsync(message.Chat,
            $"Отправлено {count} сообщений, из них успешно: {completed}, неудачно: {faulted} ",
            cancellationToken: cancellationToken);
    }


    private async Task SendMessageToUser(long userId, string message)
    {
        await _semaphoreSlim.WaitAsync();

        try
        {
            await botClient.SendTextMessageAsync(userId, message);
            await Task.Delay(33);
        }
        catch (ApiRequestException ex) when (ex.ErrorCode == 429)
        {
            var retryAfter = ex.Parameters?.RetryAfter ?? 30;
            await Task.Delay(TimeSpan.FromSeconds(retryAfter));

            try
            {
                await botClient.SendTextMessageAsync(userId, message);
            }
            catch (Exception e)
            {
                logger.LogError(e, "Error when send message to {user}", userId);
            }
        }
        finally
        {
            _semaphoreSlim.Release();
        }
    }
}