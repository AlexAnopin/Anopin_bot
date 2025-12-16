namespace Anopin.TelegramBot.Database.Models;

public enum NotificationType
{
    /// <summary>
    /// Текст.
    /// </summary>
    Text,

    /// <summary>
    /// Картинка (одна или несколько).
    /// </summary>
    Image,

    /// <summary>
    /// Видео (одно или несколько).
    /// </summary>
    Video,

    /// <summary>
    /// Документ (один или несколько).
    /// </summary>
    Document,
}