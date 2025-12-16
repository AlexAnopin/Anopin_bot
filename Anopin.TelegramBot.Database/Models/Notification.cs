using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Anopin.TelegramBot.Database.Interfaces;

namespace Anopin.TelegramBot.Database.Models;

/// <summary>
/// Таблица с запланированными уведомлениями для пользователей
/// </summary>
[Table("notifications")]
public class Notification : ITrackableEntry
{
    /// <summary>
    /// ID уведомления
    /// </summary>
    [Required]
    [Key]
    [Column("id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    /// <summary>
    /// Название уведомления
    /// </summary>
    [Required]
    [Column("name")]
    [MaxLength(255)]
    public required string Name { get; set; }

    /// <summary>
    /// Статус уведомления
    /// </summary>
    [Column("status")]
    public JobStatus Status { get; set; } = JobStatus.Created;

    /// <summary>
    /// Тип уведомления.
    /// </summary>
    [Column("type")]
    public NotificationType NotificationType { get; set; } = NotificationType.Text;

    /// <summary>
    /// Дата создания уведомления
    /// </summary>
    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// Дата последнего обновления записи -  уведомления
    /// </summary>
    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    // Navigation property for related user notifications
    [InverseProperty(nameof(UserNotification.Notification))]
    public virtual ICollection<UserNotification> Users { get; set; } = new List<UserNotification>();

    // Navigation property for custom elements
    [InverseProperty(nameof(NotificationElement.Notification))]
    public virtual ICollection<NotificationElement> Elements { get; set; } = new List<NotificationElement>();

    [InverseProperty(nameof(NotificationContent.Notification))]
    public virtual NotificationContent Content { get; set; } = null!;
}