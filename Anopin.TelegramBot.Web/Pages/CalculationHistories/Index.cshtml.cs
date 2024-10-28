using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Anopin.TelegramBot.Web.PageModels;
using Microsoft.AspNetCore.Mvc;

namespace Anopin.TelegramBot.Web.Pages.CalculationHistories;

public class IndexModel(
    IUserRepository userRepository,
    ICalculationRepository calculationRepository,
    ICalculationHistoryRepository historyRepository) : PaginatedPageModel<CalculationHistory>
{
    [BindProperty(SupportsGet = true)] public int PageNumber { get; set; } = 1;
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

        // TODO я не знаю почему, но без этой строки EF Core не загружает историю :)
        await calculationRepository.GetBalanceForUser(user.Id);
        var allHistories = await historyRepository.GetUserHistory(user.Id);
        Histories = GetPaginatedItems(allHistories.AsQueryable(), PageNumber);
        return Page();
    }
}