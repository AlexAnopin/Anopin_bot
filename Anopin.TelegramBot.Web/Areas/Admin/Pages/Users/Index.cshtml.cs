using Anopin.TelegramBot.Database.Context;
using Anopin.TelegramBot.Database.Models;
using Anopin.TelegramBot.Web.Areas.Admin.Pages.Users.Models;
using Anopin.TelegramBot.Web.PageModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Anopin.TelegramBot.Web.Areas.Admin.Pages.Users;

[Authorize(Policy = Roles.AdminPolicy)]
public class IndexModel(
    ApplicationDbContext dbContext,
    UserManager<IdentityUser> userManager) : PaginatedPageModel<UserWithRoles>
{
    [BindProperty(SupportsGet = true)] public int PageNumber { get; set; } = 1;

    public IEnumerable<UserWithRoles> Users { get; set; } = Enumerable.Empty<UserWithRoles>();

    public async Task OnGetAsync()
    {
        PageSize = 15;
        var currentUser = userManager.GetUserId(User);
        var users = await dbContext.Users.ToListAsync();
        var pagingUsers = await GetUsers(currentUser, users);
        Users = GetPaginatedItems(pagingUsers, PageNumber);
    }

    private async Task<IQueryable<UserWithRoles>> GetUsers(string? currentUser, List<IdentityUser> users)
    {
        var userWithRolesList = new List<UserWithRoles>(users.Count);
        foreach (var user in users)
        {
            var roles = await userManager.GetRolesAsync(user);
            var userWithRoles = UserWithRoles.FromIdentityUser(user, roles);
            userWithRoles.IsSelf = currentUser == user.Id;
            userWithRolesList.Add(userWithRoles);
        }

        return userWithRolesList.AsQueryable();
    }
}