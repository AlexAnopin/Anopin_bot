using Anopin.TelegramBot.Database.Models;

namespace Anopin.TelegramBot.UseCases.Services.Interfaces;

/// <summary>
/// Билдер для уведомлений.
/// </summary>
public interface INotificationBuilder
{
    /// <summary>
    /// Добавить пользователя (кому отправиться сообщение).
    /// </summary>
    /// <param name="userId">ID пользователя телеграм.</param>
    INotificationBuilder AddUser(long userId);

    /// <summary>
    /// Добавить кнопку к сообщению.
    /// </summary>
    /// <param name="text">Текст кнопки.</param>
    /// <param name="callbackDataOrUrl">Callback data или ссылка.</param>
    INotificationBuilder AddInlineButton(string text, string callbackDataOrUrl);

    /// <summary>
    /// Установить название уведомления. Отображается в БД.
    /// </summary>
    /// <param name="name">Название.</param>
    INotificationBuilder SetName(string name);

    /// <summary>
    /// Установить тип сообщения.
    /// <remarks> <see cref="IContentBuilder"/> пересоздаётся внутри. Весь контент нужно будет задавать по новой.</remarks>
    /// </summary>
    /// <param name="notificationType">Тип контента.</param>
    INotificationBuilder SetType(NotificationType notificationType);

    /// <summary>
    /// Билдер контента <see cref="IContentBuilder"/>.
    /// </summary>
    IContentBuilder ContentBuilder();

    /// <summary>
    /// Валидация уведомления. Вернёт false - если не заданы необходимые поля.
    /// </summary>
    bool IsValid();

    /// <summary>
    /// Создает уведомление и добавляет его в БД.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<Notification?> CreateAsync(CancellationToken cancellationToken);
}