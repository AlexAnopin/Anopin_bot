using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Anopin.TelegramBot.Database.Interfaces;

namespace Anopin.TelegramBot.Database.Models;

/// <summary>
/// Элементы для уведомлений
/// </summary>
[Table("custom_elements")]
public class CustomElement : IEntry
{
    /// <summary>
    /// ID - элемента
    /// </summary>
    [Required]
    [Key]
    [Column("id")]
    public long Id { get; set; }

    /// <summary>
    /// Ключ-имя для элемента
    /// </summary>
    [Required]
    [Column("key")]
    [MaxLength(128)]
    public required string Key { get; set; }

    /// <summary>
    /// Значение для элемента
    /// </summary>
    [Required]
    [Column("value")]
    [MaxLength(1024)]
    public required string Value { get; set; }
}