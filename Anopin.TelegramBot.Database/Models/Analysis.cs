using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Anopin.TelegramBot.Database.Interfaces;

namespace Anopin.TelegramBot.Database.Models;

[Table("analyses")]
public class Analysis : IEntry
{
    /// <summary>
    /// ID
    /// </summary>
    [Key]
    [Required]
    [Column("id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    /// <summary>
    /// Наименование услуги
    /// Используется в кнопке
    /// </summary>
    [Required]
    [Column("name")]
    public required string Name { get; set; }

    /// <summary>
    /// Полный текст услуги
    /// Пишется при нажатии на кнопку с услугой
    /// </summary>
    [Required]
    [Column("full_text")]
    public required string FullText { get; set; }

    /// <summary>
    /// Ссылка на кнопке (заказать)
    /// Обычно, это ссылка на личные сообщения
    /// </summary>
    [Column("link")]
    public required string? Link { get; set; }
}