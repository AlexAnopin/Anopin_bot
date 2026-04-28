using System.Text.RegularExpressions;
using Anopin.TelegramBot.Bot.Commands.Interfaces;
using Anopin.TelegramBot.Bot.Messaging;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Exceptions;

namespace Anopin.TelegramBot.Bot.Commands.Implementation.Admin;

public class NotificationCommand(
    ITelegramBotClient botClient,
    IUserRepository userRepository,
    ILogger<IMessageCommand> logger) : IMessageCommand
{
    private bool _isExecuting;

    private readonly SemaphoreSlim _semaphoreSlim = new(20, 20);

    public async Task ExecuteFromMessage(MessengerDispatchContext ctx, MessengerInboundMessage message,
        CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByMessengerAsync(message.Platform, message.MessengerChatId,
            cancellationToken);
        if (user is not { IsAdmin: true })
            return;

        var text = message.Text;
        if (string.IsNullOrEmpty(text))
            return;

        if (_isExecuting)
        {
            await ctx.Transport.SendMessageAsync(message.MessengerChatId, "Уже идет рассылка.", null,
                BotParseMode.None, cancellationToken);
            return;
        }

        const string pattern = @"/send\s+(.+)";
        var match = Regex.Match(text, pattern);
        if (!match.Success)
            return;

        string result = match.Groups[1].Value;

        _isExecuting = true;
        try
        {
            var tasks = new List<Task>();
            var users = await userRepository.GetAsync();
            foreach (var dbUser in users)
            {
                tasks.Add(SendMessageToUser(dbUser, result));
                await Task.Delay(10, cancellationToken);
            }

            await Task.WhenAll(tasks);

            var completed = tasks.Count(x => x.IsCompletedSuccessfully);
            var faulted = tasks.Count(x => x.IsFaulted);
            var count = tasks.Count;
            await ctx.Transport.SendMessageAsync(message.MessengerChatId,
                $"Отправлено {count} сообщений, из них успешно: {completed}, неудачно: {faulted} ",
                null, BotParseMode.None, cancellationToken);
        }
        finally
        {
            _isExecuting = false;
        }
    }

    private async Task SendMessageToUser(DbUser dbUser, string messageText)
    {
        await _semaphoreSlim.WaitAsync();

        try
        {
            if (dbUser.MessengerPlatform != MessengerPlatform.Telegram)
            {
                logger.LogInformation("Рассылка: пользователь {Id} пропущен (платформа {Platform}).", dbUser.Id,
                    dbUser.MessengerPlatform);
                return;
            }

            await botClient.SendMessage(dbUser.MessengerChatId, messageText);
            await Task.Delay(33);
        }
        catch (ApiRequestException ex) when (ex.ErrorCode == 429)
        {
            var retryAfter = ex.Parameters?.RetryAfter ?? 30;
            await Task.Delay(TimeSpan.FromSeconds(retryAfter));

            try
            {
                await botClient.SendMessage(dbUser.MessengerChatId, messageText);
            }
            catch (Exception e)
            {
                logger.LogError(e, "Error when send message to {user}", dbUser.MessengerChatId);
            }
        }
        finally
        {
            _semaphoreSlim.Release();
        }
    }
}
