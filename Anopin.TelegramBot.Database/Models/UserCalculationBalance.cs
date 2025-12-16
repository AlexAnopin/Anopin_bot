using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Anopin.TelegramBot.Database.Interfaces;

namespace Anopin.TelegramBot.Database.Models;

/// <summary>
/// Баланс пользователей по расчётам
/// </summary>
[Table("user_balance_calculation")]
public class UserCalculationBalance : IEntry
{
    /// <summary>
    /// Id
    /// </summary>
    [Required]
    [Key]
    [Column("id")]
    public long Id { get; set; }

    /// <summary>
    /// Идентификатор пользователя
    /// </summary>
    [Required]
    [Column("user_id")]
    [ForeignKey("user")]
    public long UserId { get; set; }

    /// <summary>
    /// Идентификатор расчётов
    /// </summary>
    [Required]
    [Column("calculation_id")]
    [ForeignKey("calculations")]
    public long CalculationId { get; set; }

    /// <summary>
    /// Оставшаяся квота для пользователя
    /// </summary>
    [Required]
    [Column("quota")]
    public int Quota { get; set; }

    /// <summary>
    /// Связь с сущностью User
    /// </summary>
    public virtual DbUser User { get; set; } = null!;

    /// <summary>
    /// Связь с сущностью Calculation
    /// </summary>
    public virtual Calculation Calculation { get; set; } = null!;
}