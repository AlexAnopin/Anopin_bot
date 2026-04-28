using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Anopin.TelegramBot.Database.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Anopin.TelegramBot.Database.Models;

/// <summary>
/// Сущность "Пользователь" (идентификация в конкретном мессенджере).
/// </summary>
[Table("user")]
[Index(nameof(MessengerPlatform), nameof(MessengerChatId), IsUnique = true)]
public class DbUser : IEntry
{
    /// <summary>
    /// Внутренний суррогатный ключ (общий для FK в истории и балансах).
    /// </summary>
    [Key]
    [Column("id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    /// <summary>
    /// Платформа мессенджера.
    /// </summary>
    [Column("messenger_platform")]
    public MessengerPlatform MessengerPlatform { get; set; }

    /// <summary>
    /// Идентификатор чата/пользователя в API мессенджера (Telegram chat id, MAX user_id и т.д.).
    /// </summary>
    [Column("messenger_chat_id")]
    public long MessengerChatId { get; set; }

    /// <summary>
    /// Никнейм в мессенджере.
    /// </summary>
    [Column("username")]
    public string? Username { get; set; }

    [Column("firstname")]
    public string? Firstname { get; set; }

    [Column("lastname")]
    public string? Lastname { get; set; }

    [Column("is_admin")]
    public bool IsAdmin { get; set; }

    [Column("last_message")]
    public DateTime? LastMessage { get; set; }
}
