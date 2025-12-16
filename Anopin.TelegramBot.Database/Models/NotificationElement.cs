using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Anopin.TelegramBot.Database.Interfaces;

namespace Anopin.TelegramBot.Database.Models;

/// <summary>
/// Список доп. элементов для уведомлений
/// </summary>
[Table("notification_elements")]
public class NotificationElement : IEntry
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
    [ForeignKey("notifications")]
    public long NotificationId { get; set; }

    /// <summary>
    /// Значение для кастомного элемента.
    /// </summary>
    [Required]
    [Column("element_value")]
    [MaxLength(1024)]
    public required string Value { get; set; }

    /// <summary>
    /// Уведомление
    /// </summary>
    public virtual Notification Notification { get; set; } = null!;
}