using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Anopin.TelegramBot.Database.Interfaces;

namespace Anopin.TelegramBot.Database.Models;

[Table("bot_messages")]
public class ResponseMessage : IEntry
{
    /// <summary>
    /// Идентификатор сообщения
    /// </summary>
    [Required]
    [Key]
    [Column("id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

    public long Id { get; set; }


    /// <summary>
    /// Текст сообщения
    /// <remarks>
    /// Если ParseMode стоит как Markdown или Html, то необходимо, чтобы сообщение экранировало различные символы
    /// </remarks>
    /// </summary>
    [Required]
    [Column("message")]
    public required string Message { get; set; }

    /// <summary>
    /// Тип формата сообщения.
    /// <remarks>
    /// None - отправляется как текст,
    ///
    /// Markdown - соответствует формату MarkdownV2
    ///
    /// Html - соответствует формату Html
    /// </remarks>
    /// </summary>
    [Required]
    [Column("parse_mode")]
    public MessageParse ParseMode { get; set; }


    // TODO add buttons ?
}