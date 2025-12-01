using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Anopin.TelegramBot.Database.Interfaces;

namespace Anopin.TelegramBot.Database.Models;

/// <summary>
/// Сущность "Пользователь".
/// Создаётся пользователь из телеграма.
/// </summary>
[Table("user")]
public class DbUser : IEntry
{
    /// <summary>
    /// ID пользователя.
    /// Совпадает с ID чатом.
    /// </summary>
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Required]
    [Column("chat_id")]
    public long Id { get; set; }

    /// <summary>
    /// Никнейм пользователя в телеграме.
    /// Обычно, это всё, что после '@'
    /// </summary>
    [Column("username")]
    public string? Username { get; set; }

    /// <summary>
    /// Имя пользователя из телеграма
    /// </summary>
    [Column("firstname")]
    public string? Firstname { get; set; }

    /// <summary>
    /// Фамилия пользователя из телеграма
    /// </summary>
    [Column("lastname")]
    public string? Lastname { get; set; }

    /// <summary>
    /// Является ли пользователь администратором
    /// (открываются ли для него новые команды)
    /// </summary>
    [Column("is_admin")]
    public bool IsAdmin { get; set; }

    /// <summary>
    /// Последнее сообщение от пользователя.
    /// </summary>
    [Column("last_message")]
    public DateTime? LastMessage { get; set; }
}