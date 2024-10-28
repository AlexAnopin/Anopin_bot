using Anopin.TelegramBot.Database.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Anopin.TelegramBot.Web.Pages.Calculations;

public class DeleteModel(ICalculationRepository calculationRepository) : PageModel
{
    [BindProperty] public long Id { get; set; }

    public IActionResult OnGet(long id)
    {
        Id = id;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (Id == 0)
            return NotFound();

        // Здесь выполните логику удаления
        bool deleteAsync = await calculationRepository.DeleteAsync(Id);
        return RedirectToPage("./Index");
    }
}