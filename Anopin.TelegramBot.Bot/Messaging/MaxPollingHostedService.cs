using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Anopin.TelegramBot.Bot.Messaging;

/// <summary>
/// Long polling GET /updates для MAX (включайте только для разработки; в prod предпочтителен webhook).
/// </summary>
public sealed class MaxPollingHostedService(
    IHttpClientFactory httpClientFactory,
    IOptions<MaxBotOptions> optionsAccessor,
    IServiceScopeFactory scopeFactory,
    ILogger<MaxPollingHostedService> logger) : BackgroundService
{
    private readonly MaxBotOptions _options = optionsAccessor.Value;
    private long? _marker;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_options.Enabled || !_options.UseLongPolling || string.IsNullOrWhiteSpace(_options.AccessToken))
        {
            logger.LogInformation("MAX long polling отключён (MaxBot:Enabled/UseLongPolling/AccessToken).");
            return;
        }

        logger.LogInformation("MAX long polling запущен.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var client = httpClientFactory.CreateClient("MaxBot");
                var qs =
                    $"updates?limit={_options.UpdatesLimit}&timeout={_options.LongPollingTimeoutSeconds}&types=message_created,message_callback";
                if (_marker.HasValue)
                    qs += $"&marker={_marker.Value}";

                using var request = new HttpRequestMessage(HttpMethod.Get, qs);
                request.Headers.TryAddWithoutValidation("Authorization", _options.AccessToken);
                request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead,
                    stoppingToken);
                if (!response.IsSuccessStatusCode)
                {
                    logger.LogWarning("MAX GET /updates failed: {code}", response.StatusCode);
                    await Task.Delay(TimeSpan.FromSeconds(3), stoppingToken);
                    continue;
                }

                var json = await response.Content.ReadAsStringAsync(stoppingToken);
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("marker", out var m) && m.TryGetInt64(out var marker))
                    _marker = marker;

                await using var scope = scopeFactory.CreateAsyncScope();
                var coordinator = scope.ServiceProvider.GetRequiredService<MaxInboundCoordinator>();
                await coordinator.HandleUpdateJsonAsync(json, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "MAX polling error");
                await Task.Delay(TimeSpan.FromSeconds(3), stoppingToken);
            }
        }
    }
}
