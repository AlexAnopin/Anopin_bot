using Anopin.TelegramBot.Database.Utilities;
using Microsoft.AspNetCore.Identity;

namespace Anopin.TelegramBot.Web.Utilities;

public static class Initialization
{
    public static async Task InitializeRolesAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var services = scope.ServiceProvider;
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
        await RoleInitialization.Initialize(roleManager, userManager);
    }
}