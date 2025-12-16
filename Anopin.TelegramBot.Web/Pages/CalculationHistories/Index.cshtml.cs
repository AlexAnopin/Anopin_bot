using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Anopin.TelegramBot.UseCases.Services.Interfaces;
using Anopin.TelegramBot.Web.PageModels;
using Microsoft.AspNetCore.Mvc;

namespace Anopin.TelegramBot.Web.Pages.CalculationHistories;

public class IndexModel(
    IUserRepository userRepository,
    IUserHistoryService historyService
) : PaginatedPageModel<CalculationHistory>
{
    public IEnumerable<CalculationHistory> Histories { get; set; } = Enumerable.Empty<CalculationHistory>();
    public DbUser DbUser { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(long? id)
    {
        PageSize = 15;
        if (id == null)
            return NotFound();

        var user = await userRepository.GetAsync(id.Value);
        if (user == null)
            return NotFound();

        DbUser = user;
        var allHistories = await historyService.GetUserHistory(user.Id);
        Histories = GetPaginatedItems(allHistories.AsQueryable(), PageNumber);
        return Page();
    }
}