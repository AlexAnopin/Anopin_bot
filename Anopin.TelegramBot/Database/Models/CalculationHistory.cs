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
    public long Id { get; set; }

    /// <summary>
    /// ID пользователя
    /// </summary>
    [Required]
    [Column("user_id")]
    public long UserId { get; set; }

    /// <summary>
    /// ID расчета
    /// </summary>
    [Required]
    [Column("calculation_id")]
    public long CalculationId { get; set; }

    /// <summary>
    /// Сообщение на запрос (дата)
    /// </summary>
    [Required]
    [Column("request_message")]
    public string Request { get; set; }


    /// <summary>
    /// Сообщение в ответе (n-m лет)
    /// </summary>
    [Required]
    [Column("response_message")]
    public string Response { get; set; }
}