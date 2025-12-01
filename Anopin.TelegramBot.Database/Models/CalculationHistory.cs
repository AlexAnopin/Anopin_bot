using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Anopin.TelegramBot.Database.Interfaces;

namespace Anopin.TelegramBot.Database.Models;

[Table("calculation_history")]
public class CalculationHistory : IEntry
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
    [ForeignKey("user")]
    public long UserId { get; set; }

    /// <summary>
    /// ID расчета
    /// </summary>
    [Required]
    [Column("calculation_id")]
    [ForeignKey("calculations")]
    public long CalculationId { get; set; }

    /// <summary>
    /// Сообщение на запрос (дата)
    /// </summary>
    [Column("request_message")]
    [MaxLength(64)]
    public required string? Request { get; set; }


    /// <summary>
    /// Сообщение в ответе (n-m лет)
    /// </summary>
    [Column("response_message")]
    [MaxLength(64)]
    public required string? Response { get; set; }


    /// <summary>
    /// Когда создано
    /// </summary>
    [Required]
    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Когда обновлено
    /// </summary>
    [Required]
    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// Связь с сущностью User
    /// </summary>
    public virtual DbUser User { get; set; } = null!;

    /// <summary>
    /// Связь с сущностью Calculation
    /// </summary>
    public virtual Calculation Calculation { get; set; } = null!;
}