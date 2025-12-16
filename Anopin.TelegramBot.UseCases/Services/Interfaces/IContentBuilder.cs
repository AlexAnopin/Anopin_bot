using Anopin.TelegramBot.Database.Models;

namespace Anopin.TelegramBot.UseCases.Services.Interfaces;

/// <summary>
/// Интерфейс для создания контента к уведомлениям.
/// </summary>
public interface IContentBuilder
{
    /// <summary>
    /// Очистить контент
    /// </summary>
    public IContentBuilder Clear();

    /// <summary>
    /// Добавить контент.
    /// <remarks>
    /// Например, для текста  - добавляет текст. А для файлов - добавляет файл. 
    /// </remarks>
    /// </summary>
    /// <param name="content">Любой контент.</param>
    public IContentBuilder Append(string content);

    /// <summary>
    /// Тип контента.
    /// </summary>
    public NotificationType GetNotificationType();

    /// <summary>
    /// Превратить в строку.
    /// </summary>
    public string Build();
}