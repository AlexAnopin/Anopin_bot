namespace Anopin.TelegramBot.Bot.Messaging;

public sealed class MaxBotOptions
{
    public const string Section = "MaxBot";

    /// <summary>Включить приём обновлений MAX (polling и/или webhook).</summary>
    public bool Enabled { get; set; }

    /// <summary>Токен из кабинета MAX.</summary>
    public string AccessToken { get; set; } = string.Empty;

    /// <summary>Базовый URL API (по умолчанию production).</summary>
    public string ApiBaseUrl { get; set; } = "https://platform-api.max.ru";

    /// <summary>Long polling для разработки (не использовать как единственный канал в prod).</summary>
    public bool UseLongPolling { get; set; } = true;

    public int LongPollingTimeoutSeconds { get; set; } = 30;

    public int UpdatesLimit { get; set; } = 100;
}
