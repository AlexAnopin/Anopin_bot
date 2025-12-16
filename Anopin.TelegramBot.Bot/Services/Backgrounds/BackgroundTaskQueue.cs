using System.Threading.Channels;

namespace Anopin.TelegramBot.Bot.Services.Backgrounds;

internal sealed class BackgroundTaskQueue : IBackgroundTaskQueue
{
    private readonly Channel<ICommandPayload> _queue = Channel
        .CreateBounded<ICommandPayload>(
            new BoundedChannelOptions(100)
            {
                FullMode = BoundedChannelFullMode.Wait
            });


    public async ValueTask QueueAsync(ICommandPayload command, CancellationToken cancellationToken) =>
        await _queue.Writer.WriteAsync(command, cancellationToken);

    public async ValueTask<ICommandPayload?> DequeueAsync(CancellationToken ct)
    {
        await _queue.Reader.WaitToReadAsync(ct);
        _queue.Reader.TryRead(out var item);
        return item;
    }
}