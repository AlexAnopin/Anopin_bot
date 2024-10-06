using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Anopin.TelegramBot.Database.Interfaces;

namespace Anopin.TelegramBot.Database.Models;

[Table("links")]
public class LinkInfo : IEntry
{
    /// <summary>
    /// Id
    /// </summary>
    [Key]
    [Required]
    [Column("id")]
    public long Id { get; set; }

    /// <summary>
    /// Ссылка на группу, для рекламы
    /// </summary>
    [Column("group_link")]
    [Required]
    public string GroupLink { get; set; }

    /// <summary>
    /// Ссылка на группу, для проверки подписки
    /// </summary>
    [Column("group_subscription_link")]
    [Required]
    public string GroupSubscriptionLink { get; set; }

    /// <summary>
    /// Ссылка на личные сообщения
    /// </summary>
    [Column("private_link")]
    [Required]
    public string PrivateChatLink { get; set; }
}