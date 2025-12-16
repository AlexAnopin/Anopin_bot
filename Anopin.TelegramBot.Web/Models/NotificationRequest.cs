using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Anopin.TelegramBot.Database.Models;

namespace Anopin.TelegramBot.Web.Models;

public class NotificationRequest
{
    /// <summary>
    /// Название рассылки
    /// </summary>
    [Required(ErrorMessage = "Название для уведомления - обязательное поле")]
    [MaxLength(255)]
    [DisplayName("Наименование")]
    public string? NotificationName { get; set; }

    /// <summary>
    /// Текст рассылки
    /// </summary>
    [Required(ErrorMessage = "Текст для уведомления - обязательное поле")]
    [MaxLength(3000)]
    [DisplayName("Сообщение")]
    public string? NotificationText { get; set; }

    /// <summary>
    /// Кастомные элементы рассылки
    /// </summary>
    [DisplayName("Кастомные элементы")]
    public IList<CustomElementForm> CustomElements { get; set; } = [];

    /// <summary>
    /// Пользователи, для которых нужна рассылка
    /// </summary>
    [DisplayName("Пользователи")]
    public IList<UserForm> Users { get; set; } = [];
}

public class CustomElementForm
{
    public long CustomElementId { get; set; }

    [Required(ErrorMessage = "Текст для кнопки обязательное поле.")]
    public required string KeyText { get; set; }

    [Required(ErrorMessage = "Значение для кнопки обязательное поле.")]
    public required string ValueText { get; set; }

    public string? ValueDescription { get; set; }
    public bool Removed { get; set; }
}

public class UserForm
{
    public long UserId { get; private set; }

    public string? Username { get; private set; }

    public string? FirstName { get; private set; }

    public string? LastName { get; private set; }

    public bool IsAdmin { get; private set; }

    public bool IsChecked { get; set; }

    public static UserForm FromDbUser(DbUser user)
    {
        return new UserForm()
        {
            UserId = user.Id,
            Username = user.Username,
            FirstName = user.Firstname,
            LastName = user.Lastname,
            IsAdmin = user.IsAdmin
        };
    }

    public static UserForm FromId(long userId)
    {
        return new UserForm()
        {
            UserId = userId,
        };
    }
}