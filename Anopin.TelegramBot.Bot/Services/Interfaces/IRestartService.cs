namespace Anopin.TelegramBot.Bot.Services.Interfaces;

public interface IRestartService 
{
    /// <summary>
    /// Ожидает новую команду на перезапуск сервиса.
    /// </summary>
    Task WaitForRestartAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Запрашивает перезапуск.
    /// </summary>
    void RequestRestart();

    /// <summary>
    /// Отмена последнего запроса на обновление.
    /// </summary>
    void CancelRestart();

    /// <summary>
    /// Запланировал ли перезапуск.
    /// </summary>
    bool IsRestartRequested { get; }

    /// <summary>
    /// Время до следующего рестарта (null если не запланировано).
    /// </summary>
    TimeSpan? TimeUntilRestart { get; }
}