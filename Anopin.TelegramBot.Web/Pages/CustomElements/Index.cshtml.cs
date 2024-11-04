using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Anopin.TelegramBot.Web.PageModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Anopin.TelegramBot.Web.Pages.CustomElements;

[Authorize(Policy = Roles.AdminPolicy)]
public class IndexModel(ICustomElementRepository repository) : PaginatedPageModel<CustomElement>
{
    public IEnumerable<CustomElement> Items { get; set; } = Enumerable.Empty<CustomElement>();

    public async Task<IActionResult> OnGetAsync()
    {
        var elements = await repository.GetAsync();
        Items = GetPaginatedItems(elements.AsQueryable(), PageNumber);
        return Page();
    }
}