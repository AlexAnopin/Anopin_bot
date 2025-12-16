namespace Anopin.TelegramBot.Bot.Services.Backgrounds;

public interface IBackgroundTaskQueue
{
    ValueTask QueueAsync(ICommandPayload command, CancellationToken cancellationToken);
    ValueTask<ICommandPayload?> DequeueAsync(CancellationToken ct);
}