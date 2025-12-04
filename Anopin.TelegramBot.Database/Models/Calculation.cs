using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Anopin.TelegramBot.Database.Interfaces;

namespace Anopin.TelegramBot.Database.Models;

/// <summary>
/// Таблица с расчётами и их максимальными значениями
/// </summary>
[Table("calculations")]
public class Calculation : IEntry
{
    /// <summary>
    /// ID уникальный расчёта
    /// </summary>
    [Required]
    [Key]
    [Column("id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    /// <summary>
    /// Отображаемое имя расчета
    /// </summary>
    [Required]
    [Column("name")]
    public required string Name { get; set; }

    /// <summary>
    /// Максимальная квота для одного пользователя
    /// </summary>
    [Required]
    [Column("quota_per_user")]
    public int QuotaPerUser { get; set; }


    /// <summary>
    /// Искомые числа для расчёта
    /// (аналог параметра 'e' при отправке запроса на бэкенд)
    /// Является строкой с числами от 1 до 22 через запятую.
    ///
    /// Например: "1,6,8,19,20"
    /// </summary>
    [Required]
    [Column("calculation_numbers")]
    public required string CalculationNumbers { get; set; }


    /// <summary>
    /// Дополнительное сообщение после расчета
    /// </summary>
    [Column("after_message")]
    [MaxLength(1024)]
    public string? AfterMessage { get; set; }
    
    /// <summary>
    /// Альтернативное название при ответе, может не быть, тогда используется Name.
    /// </summary>
    [Column("alternative_name")]
    [MaxLength(256)]
    public string? AlternativeName { get; set; }
}