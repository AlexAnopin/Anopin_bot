using Anopin.TelegramBot.Database.Models;
using Serilog;
using Serilog.Events;

namespace Anopin.TelegramBot.Web.Utilities;

public static class Registration
{
    public static IServiceCollection AddRoles(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddAuthorizationBuilder()
            .AddPolicy(Roles.ReadPolicy, policy => policy.RequireRole(Roles.Admin, Roles.Member))
            .AddPolicy(Roles.AdminPolicy, policy => policy.RequireRole(Roles.Admin));

        return serviceCollection;
    }

    public static IServiceCollection AddSerilog(this IServiceCollection serviceCollection, IConfiguration configuration)
    {
        serviceCollection.AddSerilog((services, lc) => lc
            .ReadFrom.Configuration(configuration)
            .ReadFrom.Services(services)
            .Enrich.FromLogContext()
            .WriteTo.Console()
            .WriteTo.File(
                System.IO.Path.Combine("LogFiles", "log.txt"),
                rollingInterval: RollingInterval.Day,
                fileSizeLimitBytes: 10 * 1024 * 1024,
                retainedFileCountLimit: 2,
                rollOnFileSizeLimit: true,
                shared: true,
                flushToDiskInterval: TimeSpan.FromSeconds(10)));


        return serviceCollection;
    }
}