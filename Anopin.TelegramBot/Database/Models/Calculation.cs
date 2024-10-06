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
    public long Id { get; set; }

    /// <summary>
    /// Отображаемое имя расчета
    /// </summary>
    [Required]
    [Column("name")]
    public string Name { get; set; }

    /// <summary>
    /// Максимальная квота для одного пользователя
    /// </summary>
    [Required]
    [Column("quota_per_user")]
    public int QuotaPerUser { get; set; }
}