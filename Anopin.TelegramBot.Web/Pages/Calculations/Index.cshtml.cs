using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Anopin.TelegramBot.Web.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Anopin.TelegramBot.Web.Pages.Calculations;

public class IndexModel(ICalculationRepository repository) : PageModel
{
    public IEnumerable<Calculation> Calculations { get; set; } = default!;

    public async Task OnGetAsync() =>
        Calculations = await repository.GetAsync();
}