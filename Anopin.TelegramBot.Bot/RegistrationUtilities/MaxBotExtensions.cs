using Anopin.TelegramBot.Bot.Messaging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Anopin.TelegramBot.Bot.RegistrationUtilities;

public static class MaxBotExtensions
{
    public static IServiceCollection AddMaxBot(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<MaxBotOptions>(configuration.GetSection(MaxBotOptions.Section));

        services.AddHttpClient("MaxBot", (sp, client) =>
        {
            var opt = configuration.GetSection(MaxBotOptions.Section).Get<MaxBotOptions>() ?? new MaxBotOptions();
            client.BaseAddress = new Uri(opt.ApiBaseUrl.TrimEnd('/') + "/");
            client.Timeout = TimeSpan.FromMinutes(2);
        });

        services.AddSingleton<MaxMessengerTransport>();
        services.AddScoped<MaxInboundCoordinator>();
        services.AddHostedService<MaxPollingHostedService>();

        return services;
    }
}
