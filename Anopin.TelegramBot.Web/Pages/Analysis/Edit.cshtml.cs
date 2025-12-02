using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Anopin.TelegramBot.Bot.Services.Interfaces;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Anopin.TelegramBot.Web.Pages.Analysis;

public class EditModel(IAnalysisRepository analysisRepository, IRestartService restartService) : PageModel
{
    [BindProperty] public InputModel Input { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(long? id)
    {
        if (id == null)
            return Page();

        var analysis = await analysisRepository.GetAsync(id.Value);
        if (analysis == null)
            return NotFound();

        Input = new InputModel()
        {
            Id = analysis.Id,
            FullText = analysis.FullText,
            Link = analysis.Link,
            Name = analysis.Name
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();


        Database.Models.Analysis? analysis;
        if (Input.Id == null)
        {
            analysis = new Database.Models.Analysis()
            {
                Name = Input.Name!,
                FullText = Input.FullText!,
                Link = Input.Link,
            };

            await analysisRepository.AddAsync(analysis);
        }
        else
        {
            analysis = await analysisRepository.GetAsync(Input.Id.Value);
            if (analysis == null)
                return NotFound();

            analysis.Name = Input.Name ?? analysis.Name;
            analysis.FullText = Input.FullText ?? analysis.FullText;
            analysis.Link = Input.Link ?? analysis.Link;

            var result = await analysisRepository.UpdateAsync(analysis);
            if (result == null)
                return BadRequest();
        }

        restartService.RequestRestart();
        return RedirectToPage("./Index");
    }

    public class InputModel
    {
        public long? Id { get; set; }

        [DisplayName("Наименование услуги")]
        [Required(ErrorMessage = "Поле 'Наименование услуги' обязательно для заполнения.")]
        [StringLength(100, ErrorMessage = "Наименование услуги не должно превышать 100 символов.")]

        public string? Name { get; set; }

        [DisplayName("Ссылка в кнопке 'Для заказа нажми сюда'")]
        [Required(ErrorMessage = "Поле 'Ссылка' обязательно для заполнения.")]
        [Url(ErrorMessage = "Поле 'Ссылка' должно быть допустимым URL.")]
        public string? Link { get; set; }

        [DisplayName("Полный текст")]
        [Required(ErrorMessage = "Поле 'Полный текст' обязательно для заполнения.")]
        [StringLength(2000, ErrorMessage = "Полный текст не должен превышать 2000 символов.")]
        public string? FullText { get; set; }
    }
}