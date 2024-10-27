using Anopin.TelegramBot.Database.Models;
using Microsoft.AspNetCore.Identity;

namespace Anopin.TelegramBot.Database.Utilities;

public static class RoleInitialization
{
    public static async Task Initialize(RoleManager<IdentityRole> roleManager, UserManager<IdentityUser> userManager)
    {
        await CreateSuperAdminRole(roleManager, userManager);
        await CreateMemberRole(roleManager);
    }


    private static async Task CreateMemberRole(RoleManager<IdentityRole> roleManager)
    {
        bool isRoleExists = await roleManager.RoleExistsAsync(Roles.Member);
        if (isRoleExists)
            return;

        var role = new IdentityRole(Roles.Member);
        await roleManager.CreateAsync(role);
    }

    private static async Task CreateSuperAdminRole(RoleManager<IdentityRole> roleManager,
        UserManager<IdentityUser> userManager)
    {
        bool isRoleExists = await roleManager.RoleExistsAsync(Roles.Admin);
        if (isRoleExists)
            return;

        var role = new IdentityRole(Roles.Admin);
        await roleManager.CreateAsync(role);


        var adminUser = await userManager.FindByNameAsync(Roles.Admin);
        if (adminUser == null)
        {
            adminUser = new IdentityUser(Roles.Admin)
            {
                Email = "admin@example.com"
            };

            await userManager.CreateAsync(adminUser, "admin");
        }

        // Назначить роль по умолчанию
        await userManager.AddToRoleAsync(adminUser, Roles.Admin);
    }
}