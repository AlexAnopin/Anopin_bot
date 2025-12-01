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
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

    public long Id { get; set; }

    /// <summary>
    /// Ключ-имя для элемента
    /// </summary>
    [Required]
    [Column("key")]
    [MaxLength(128)]
    public required string Key { get; set; }


    /// <summary>
    /// Читаемое название ключа
    /// <remarks>
    /// Например, "кнопка с ссылкой"
    /// </remarks>
    /// </summary>
    [Required]
    [Column("key_name")]
    [MaxLength(255)]
    public required string KeyName { get; set; }

    /// <summary>
    ///  Читаемое название для значений
    /// <remarks>
    /// Например, "Название ссылки"
    /// </remarks>
    /// </summary>
    [Required]
    [Column("value_name")]
    [MaxLength(255)]
    public required string ValueName { get; set; }

    /// <summary>
    ///  Описание  для значений
    /// <remarks>
    /// Например, "Для ссылки на диалог используйте t.me/telegram_login"
    /// </remarks>
    /// </summary>
    [Column("value_description")]
    [MaxLength(1024)]
    public string? ValueDescription { get; set; } = null;
}