using Microsoft.Extensions.Hosting;

namespace Anopin.TelegramBot.Bot;

public class QueuedTaskWorker : BackgroundService
{
    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        throw new NotImplementedException();
        //https://learn.microsoft.com/en-us/aspnet/core/fundamentals/host/hosted-services?view=aspnetcore-8.0&tabs=visual-studio
    }
    
    
}