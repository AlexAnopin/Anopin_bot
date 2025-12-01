using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Anopin.TelegramBot.Database.Interfaces;

namespace Anopin.TelegramBot.Database.Models;

/// <summary>
/// Список доп. элементов для уведомлений
/// </summary>
[Table("notification_custom_elements")]
public class NotificationCustomElement : IEntry
{
    /// <summary>
    /// ID доп. элемента
    /// </summary>
    [Key]
    [Column("id")]
    [Required]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

    public long Id { get; set; }

    /// <summary>
    /// ID уведомления
    /// </summary>
    [Required]
    [Column("notification_id")]
    public long NotificationId { get; set; }

    /// <summary>
    /// ID кастомного элемента
    /// </summary>
    [Required]
    [Column("custom_element_id")]
    public long CustomElementId { get; set; }

    [Required]
    [Column("element_value")]
    [MaxLength(1024)]
    public required string Value { get; set; }

    /// <summary>
    /// Кастомный элемент
    /// </summary>
    [ForeignKey(nameof(CustomElementId))]
    public virtual CustomElement CustomElement { get; set; } = null!;

    /// <summary>
    /// Уведомление
    /// </summary>
    [ForeignKey(nameof(NotificationId))]
    public virtual Notification Notification { get; set; } = null!;
}