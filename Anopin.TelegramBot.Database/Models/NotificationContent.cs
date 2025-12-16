using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Anopin.TelegramBot.Database.Interfaces;

namespace Anopin.TelegramBot.Database.Models;

[Table("notification_contents")]
public class NotificationContent : IEntry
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
    /// Контент сообщения, например:
    /// текст
    /// ссылка на картинку (или путь),
    /// ссылка на видео (или путь)
    /// и другое
    /// </summary>
    [Required]
    [Column("content_data")]
    [MaxLength(25000)]
    public required string Content { get; set; }


    public virtual Notification Notification { get; set; } = null!;
}