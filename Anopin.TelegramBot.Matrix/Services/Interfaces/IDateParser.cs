namespace Anopin.TelegramBot.Matrix.Services.Interfaces;

/// <summary>
/// Парсер даты
/// </summary>
public interface IDateParser
{
    /// <summary>
    /// Парсит из строки дату.
    /// Формат строки не важен, из строки достанет только значения формата:
    /// [dd]?[dd]?[dddd]
    ///
    /// Где dd - только цифры от 1 до 2,
    ///
    /// dddd - цифры от 1 до 4,
    ///
    /// ? - любой символ
    /// </summary>
    /// <param name="stringInput">Строка на вход. Может содержать любые символы дополнительно кроме даты</param>
    /// <param name="dateTime">Получившаяся дата</param>
    /// <returns>true - если удалось спарсить дату из строки</returns>
    bool TryParseDateFromString(string stringInput, out DateTime dateTime);
}