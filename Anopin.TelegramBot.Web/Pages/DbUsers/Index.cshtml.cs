using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Anopin.TelegramBot.Web.PageModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Anopin.TelegramBot.Web.Pages.DbUsers;

[Authorize(Policy = Roles.ReadPolicy)]
public class IndexModel(IUserRepository userRepository) : PaginatedPageModel<DbUser>
{
    [BindProperty(SupportsGet = true)] 
    public int PageNumber { get; set; } = 1;

    public IEnumerable<DbUser> Items { get; set; } = Enumerable.Empty<DbUser>();

    public async Task OnGetAsync()
    {
        var users  = await userRepository.GetAsync();
        var usersQuery = users.AsQueryable();
        Items = GetPaginatedItems(usersQuery, PageNumber);        
    }
}