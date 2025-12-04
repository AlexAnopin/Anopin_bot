using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Anopin.TelegramBot.Bot.Services.Interfaces;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Anopin.TelegramBot.Web.Pages.Calculations;

public class EditModel(ICalculationRepository calculationRepository, IRestartService restartService) : PageModel
{
    [BindProperty] public InputModel Input { get; set; } = new();


    public async Task<IActionResult> OnGetAsync(long? id)
    {
        if (id == null)
            return Page();

        var calculation = await calculationRepository.GetAsync(id.Value);
        if (calculation == null)
            return NotFound();

        Input = new InputModel()
        {
            Id = calculation.Id,
            Numbers = calculation.CalculationNumbers,
            QuotaPerUser = calculation.QuotaPerUser,
            Name = calculation.Name,
            AfterMessage = calculation.AfterMessage,
            AlternativeName = calculation.AlternativeName
        };

        return Page();
    }


    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();


        Calculation? calculation;
        if (Input.Id == null)
        {
            calculation = new Calculation()
            {
                CalculationNumbers = Input.Numbers!,
                Name = Input.Name!,
                QuotaPerUser = Input.QuotaPerUser,
                AfterMessage = Input.AfterMessage,
                AlternativeName = Input.AlternativeName
            };

            await calculationRepository.AddAsync(calculation);
        }
        else
        {
            calculation = await calculationRepository.GetAsync(Input.Id.Value);
            if (calculation == null)
                return NotFound();

            calculation.Name = Input.Name ?? calculation.Name;
            calculation.CalculationNumbers = Input.Numbers ?? calculation.CalculationNumbers;
            calculation.QuotaPerUser = Input.QuotaPerUser;
            calculation.AfterMessage = Input.AfterMessage;
            calculation.AlternativeName = Input.AlternativeName;

            var result = await calculationRepository.UpdateAsync(calculation);
            if (result == null)
                return BadRequest();
        }

        restartService.RequestRestart();
        return RedirectToPage("./Index");
    }


    public class InputModel
    {
        public long? Id { get; set; }

        [DisplayName("Наименование расчёта")]
        [Required(ErrorMessage = "Поле 'Наименование расчёта' обязательно для заполнения.")]
        [StringLength(50, ErrorMessage = "Наименование услуги не должно превышать 50 символов.")]
        public string? Name { get; set; }

        [DisplayName("Числа для расчёта")]
        [Required(ErrorMessage = "Поле 'Числа для расчёта' обязательно для заполнения.")]
        public string? Numbers { get; set; }

        [DisplayName("Значение по умолчанию для нового пользователя")]
        [Required(ErrorMessage = "Поле 'Значение по умолчанию' обязательно для заполнения.")]
        public int QuotaPerUser { get; set; }
        
        [DisplayName("Название расчета при ответе")]
        public string? AlternativeName { get; set; }

        [DisplayName("Сообщение после расчёта")]
        public string? AfterMessage { get; set; }
    }
}