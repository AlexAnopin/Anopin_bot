using Anopin.TelegramBot.Database.Models;

namespace Anopin.TelegramBot.Web.Utilities;

public static class Registration
{
    public static IServiceCollection AddRoles(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddAuthorizationBuilder()
            .AddPolicy(Roles.ReadPolicy, policy =>  policy.RequireRole(Roles.Admin, Roles.Member))
            .AddPolicy(Roles.AdminPolicy, policy => policy.RequireRole(Roles.Admin));

        return serviceCollection;
    }
}