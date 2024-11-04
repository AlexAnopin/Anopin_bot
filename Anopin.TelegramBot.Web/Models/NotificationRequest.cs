using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Anopin.TelegramBot.Web.Pages.Notifications;

namespace Anopin.TelegramBot.Web.Models;

public class NotificationRequest
{
    [Required(ErrorMessage = "Название для уведомления - обязательное поле")]
    [MaxLength(255)]
    [DisplayName("Наименование")]
    public string NotificationName { get; set; }

    [Required(ErrorMessage = "Текст для уведомления - обязательное поле")]
    [MaxLength(3000)]
    [DisplayName("Сообщение")]
    public string NotificationText { get; set; }


    [DisplayName("Кастомные элементы")] public IList<CustomElementForm> CustomElements { get; set; } = [];

    [DisplayName("Пользователи")] public IList<UserForm> Users { get; set; } = [];
}

public class UserForm
{
    public long UserId { get; set; }

    public string UserFullName { get; set; }

    public bool Checked { get; set; }
}

public class CustomElementForm
{
    public long CustomElementId { get; set; }

    [Required(ErrorMessage = "Текст для кнопки обязательное поле.")]
    public string KeyText { get; set; }

    [Required(ErrorMessage = "Значение для кнопки обязательное поле.")]
    public string ValueText { get; set; }

    public string? ValueDescription { get; set; }
    public bool Removed { get; set; }
}