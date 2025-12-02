using Anopin.TelegramBot.Bot.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace Anopin.TelegramBot.Bot.Services;

public sealed class RestartService(ILogger<IRestartService> logger) : IRestartService, IDisposable
{
    private readonly TimeSpan _restartDelay = TimeSpan.FromSeconds(30);
    private readonly object _lockObj = new();

    private CancellationTokenSource? _restartCts;
    private DateTime? _restartScheduleAt;
    private TaskCompletionSource<bool>? _restartTaskCompletionSource;

    public bool IsRestartRequested
    {
        get
        {
            lock (_lockObj)
            {
                return _restartCts != null && !_restartCts.Token.IsCancellationRequested;
            }
        }
    }


    public TimeSpan? TimeUntilRestart
    {
        get
        {
            lock (_lockObj)
            {
                if (_restartScheduleAt == null)
                    return null;

                var remaining = _restartScheduleAt.Value - DateTime.UtcNow;
                return remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero;
            }
        }
    }

    public async Task WaitForRestartAsync(CancellationToken cancellationToken = default)
    {
        TaskCompletionSource<bool> tcs;
        lock (_lockObj)
        {
            if (_restartTaskCompletionSource == null)
            {
                _restartTaskCompletionSource =
                    new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            }

            tcs = _restartTaskCompletionSource;
        }

        try
        {
            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            lock (_lockObj)
            {
                if (_restartCts != null && !_restartCts.Token.IsCancellationRequested)
                    _ = ScheduleRestartAsync(_restartCts.Token);
            }


            var completedTask = await Task.WhenAny(
                    tcs.Task,
                    Task.Delay(Timeout.Infinite, linkedCts.Token))
                .ConfigureAwait(false);

            if (completedTask == tcs.Task)
            {
                logger.LogInformation("Restart signal received");
            }
        }
        catch (OperationCanceledException)
        {
            logger.LogDebug("Wait for restart was cancelled");
            throw;
        }
    }

    public void RequestRestart()
    {
        lock (_lockObj)
        {
            logger.LogInformation("Restart requested. Resetting timer to {Delay} seconds",
                _restartDelay.TotalSeconds);

            _restartCts?.Cancel();
            _restartCts?.Dispose();

            _restartCts = new CancellationTokenSource();
            _restartScheduleAt = DateTime.UtcNow.Add(_restartDelay);

            _ = ScheduleRestartAsync(_restartCts.Token);
        }
    }

    public void CancelRestart()
    {
        lock (_lockObj)
        {
            logger.LogInformation("Restart cancelled");

            _restartCts?.Cancel();
            _restartCts?.Dispose();
            _restartCts = null;
            _restartScheduleAt = null;
        }
    }

    private async Task ScheduleRestartAsync(CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(_restartDelay, cancellationToken).ConfigureAwait(false);

            lock (_lockObj)
            {
                if (_restartCts != null && _restartCts.Token == cancellationToken &&
                    !cancellationToken.IsCancellationRequested)
                {
                    logger.LogInformation("Restart delay elapsed. Triggering restart...");

                    _restartTaskCompletionSource?.TrySetResult(true);
                    _restartTaskCompletionSource = null;

                    _restartCts = null;
                    _restartScheduleAt = null;
                }
            }
        }
        catch (OperationCanceledException)
        {
            logger.LogDebug("Restart timer was reset");
        }
    }


    public void Dispose()
    {
        Dispose(true);
    }


    private void Dispose(bool disposed)
    {
        if (disposed)
        {
            lock (_lockObj)
            {
                _restartCts?.Dispose();
                _restartTaskCompletionSource?.TrySetCanceled();
            }

            GC.SuppressFinalize(this);
        }
    }

    ~RestartService() => Dispose(false);
}