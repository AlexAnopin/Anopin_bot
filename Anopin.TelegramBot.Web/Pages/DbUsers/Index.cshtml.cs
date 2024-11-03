using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Anopin.TelegramBot.Web.PageModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Anopin.TelegramBot.Web.Pages.DbUsers;

[Authorize(Policy = Roles.ReadPolicy)]
public class IndexModel(IUserRepository userRepository) : PaginatedPageModel<DbUser>
{
    [BindProperty(SupportsGet = true)] public string? SearchString { get; set; }

    public IEnumerable<DbUser> Items { get; set; } = Enumerable.Empty<DbUser>();

    public async Task OnGetAsync()
    {
        var users = await userRepository.GetAsync();
        IQueryable<DbUser> usersQuery;
        if (!string.IsNullOrEmpty(SearchString))
            usersQuery = users.Where(x =>
                    (x.Username?.Contains(SearchString) ?? false) ||
                    (x.Firstname?.Contains(SearchString) ?? false))
                .AsQueryable();

        else
            usersQuery = users.AsQueryable();

        Items = GetPaginatedItems(usersQuery, PageNumber);
    }

    public async Task<IActionResult> ToggleAdminStatus(long userId, bool isAdmin)
    {
        var user = await userRepository.GetAsync(userId);
        if (user == null)
            return NotFound($"User with id `{userId}` is not found");

        user.IsAdmin = isAdmin;
        await userRepository.UpdateAsync(user);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostRevokeAsync(long id) =>
        await ToggleAdminStatus(id, false);

    public async Task<IActionResult> OnPostMakeAsync(long id) =>
        await ToggleAdminStatus(id, true);
}