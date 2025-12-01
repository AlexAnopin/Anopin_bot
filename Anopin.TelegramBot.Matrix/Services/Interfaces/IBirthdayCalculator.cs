using Anopin.TelegramBot.Matrix.Models;

namespace Anopin.TelegramBot.Matrix.Services.Interfaces;

/// <summary>
/// Калькулятор дня рождения
/// </summary>
public interface IBirthdayCalculator
{
    /// <summary>
    /// Считает информацию о ближайшем дне рождении
    /// </summary>
    /// <param name="birthday">День рождения</param>
    /// <returns><see cref="BirthdayInfo"/></returns>
    BirthdayInfo CalculateBirthdayInfo(DateTime birthday);
}