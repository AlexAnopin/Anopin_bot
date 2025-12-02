using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using Anopin.TelegramBot.Bot.Services.Interfaces;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Anopin.TelegramBot.Web.Pages.CustomElements;

[Authorize(Policy = Roles.AdminPolicy)]
public class EditModel(ICustomElementRepository repository, IRestartService restartService) : PageModel
{
    [BindProperty] public InputModel Input { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(long? id)
    {
        if (id == null)
            return Page();

        var element = await repository.GetAsync(id.Value);
        if (element == null)
            return NotFound();

        Input = new InputModel()
        {
            Id = element.Id,
            KeyName = element.KeyName,
            Key = element.Key,
            ValueDescription = element.ValueDescription,
            ValueName = element.ValueName
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();


        CustomElement? entry;
        if (Input.Id == null)
        {
            entry = new CustomElement()
            {
                Key = Input.Key!,
                KeyName = Input.KeyName!,
                ValueName = Input.ValueName!,
                ValueDescription = Input.ValueDescription,
            };

            await repository.AddAsync(entry);
        }
        else
        {
            entry = await repository.GetAsync(Input.Id.Value);
            if (entry == null)
                return NotFound();

            entry.Key = Input.Key ?? entry.Key;
            entry.KeyName = Input.KeyName ?? entry.KeyName;
            entry.ValueName = Input.ValueName ?? entry.ValueName;
            entry.ValueDescription = Input.ValueDescription ?? entry.ValueDescription;

            var result = await repository.UpdateAsync(entry);
            if (result == null)
                return BadRequest();
        }

        restartService.RequestRestart();
        return RedirectToPage("./Index");
    }

    public class InputModel
    {
        public long? Id { get; set; }

        [DisplayName("Ключ")]
        [Required(ErrorMessage = "Поле 'Ключ' обязательно для заполнения.")]
        [StringLength(128, ErrorMessage = "Ключ не более 128 символов.")]
        public string? Key { get; set; }

        [DisplayName("Читаемое название ключа")]
        [Required(ErrorMessage = "Поле 'Название ключа' обязательно для заполнения.")]
        [StringLength(255, ErrorMessage = "Название не более 255 символов.")]

        public string? KeyName { get; set; }


        [DisplayName("Читаемое название значений")]
        [Required(ErrorMessage = "Поле 'Название значений' обязательно для заполнения.")]
        [StringLength(255, ErrorMessage = "Название не более 255 символов.")]

        public string? ValueName { get; set; }

        [DisplayName("Описание значений")]
        [StringLength(1024, ErrorMessage = "Название не более 1024 символов.")]
        public string? ValueDescription { get; set; }
    }
}