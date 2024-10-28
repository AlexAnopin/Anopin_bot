using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Anopin.TelegramBot.Web.PageModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Anopin.TelegramBot.Web.Pages.Calculations;

[Authorize(Policy = Roles.ReadPolicy)]
public class IndexModel(ICalculationRepository repository) : PaginatedPageModel<Calculation>
{
    [BindProperty(SupportsGet = true)] public int PageNumber { get; set; } = 1;
    public IEnumerable<Calculation> Calculations { get; set; } = Enumerable.Empty<Calculation>();

    public async Task OnGetAsync()
    {
        PageSize = 25;
        var calculations = await repository.GetAsync();
        Calculations = GetPaginatedItems(calculations.AsQueryable(), PageNumber);
    }
}