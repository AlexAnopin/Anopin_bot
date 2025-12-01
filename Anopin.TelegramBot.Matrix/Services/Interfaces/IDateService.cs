namespace Anopin.TelegramBot.Matrix.Services.Interfaces;

/// <summary>
/// Сервис для получения текущей даты.
/// Нужен для тестов
/// </summary>
public interface IDateService
{
    /// <summary>
    /// Получить текущую дату
    /// </summary>
    /// <returns></returns>
    DateTime Now();
}