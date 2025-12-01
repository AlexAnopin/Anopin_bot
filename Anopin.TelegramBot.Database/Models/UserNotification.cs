using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Anopin.TelegramBot.Database.Interfaces;

namespace Anopin.TelegramBot.Database.Models;

/// <summary>
/// Уведомления для пользователей
/// </summary>
[Table("user_notifications")]
public class UserNotification : IEntry
{
    /// <summary>
    /// ID 
    /// </summary>
    [Required]
    [Key]
    [Column("id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    /// <summary>
    /// ID пользователя
    /// </summary>
    [Required]
    [Column("user_id")]
    public long UserId { get; set; }

    /// <summary>
    /// ID уведомления
    /// </summary>
    [Required]
    [Column("notification_id")]
    public long NotificationId { get; set; }

    /// <summary>
    /// Отправлено время дата
    /// </summary>

    [Column("sent_at")]
    public DateTime? SentAt { get; set; }

    /// <summary>
    /// Статус выполнения
    /// </summary>
    [Column("status")]
    public JobStatus Status { get; set; }

    /// <summary>
    /// virtual user
    /// </summary>
    [ForeignKey(nameof(UserId))]
    public virtual DbUser User { get; set; } = null!;

    /// <summary>
    /// virtual notification
    /// </summary>
    [ForeignKey(nameof(NotificationId))]
    public virtual Notification Notification { get; set; } = null!;
}