using Anopin.TelegramBot.Database.Interfaces;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Anopin.TelegramBot.Web.Pages.Analysis;

public class IndexModel(IAnalysisRepository repository) : PageModel
{
    public IEnumerable<Database.Models.Analysis> Analyses { get; set; } = default!;

    public async Task OnGetAsync() =>
        Analyses = await repository.GetAsync();
}