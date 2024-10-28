using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Anopin.TelegramBot.Web.PageModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Anopin.TelegramBot.Web.Pages.Analysis;

[Authorize(Policy = Roles.ReadPolicy)]
public class IndexModel(IAnalysisRepository repository) : PaginatedPageModel<Database.Models.Analysis>
{
    [BindProperty(SupportsGet = true)] public int PageNumber { get; set; } = 1;
    public IEnumerable<Database.Models.Analysis> Items { get; set; } = Enumerable.Empty<Database.Models.Analysis>();

    public async Task OnGetAsync()
    {
        PageSize = 5;
        var analysis = await repository.GetAsync();
        Items = GetPaginatedItems(analysis.AsQueryable(), PageNumber);
    }
}