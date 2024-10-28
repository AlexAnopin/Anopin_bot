using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Anopin.TelegramBot.Web.PageModels;
using Microsoft.AspNetCore.Mvc;

namespace Anopin.TelegramBot.Web.Pages.CalculationBalances;

public class IndexModel(IUserRepository userRepository, ICalculationRepository calculationRepository)
    : PaginatedPageModel<UserCalculationBalance>
{
    [BindProperty(SupportsGet = true)] public int PageNumber { get; set; } = 1;
    public IEnumerable<UserCalculationBalance> UserBalance { get; set; } = Enumerable.Empty<UserCalculationBalance>();

    public DbUser DbUser { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(long? id)
    {
        if (id == null)
            return NotFound();

        var user = await userRepository.GetAsync(id.Value);
        if (user == null)
            return NotFound();

        DbUser = user;
        var balances = await calculationRepository.GetBalanceForUser(user.Id);
        UserBalance = GetPaginatedItems(balances.AsQueryable(), PageNumber);
        return Page();
    }

    public async Task<IActionResult> OnPostResetAsync(long userId, long calculationId)
    {
        // Логика сброса квоты для расчета
        await calculationRepository.ResetUserBalance(userId, calculationId);

        // Перезагружаем страницу для отображения обновленных данных
        return RedirectToPage(new {id = userId});
    }
}