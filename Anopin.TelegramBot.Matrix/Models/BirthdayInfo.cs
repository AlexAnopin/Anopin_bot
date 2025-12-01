namespace Anopin.TelegramBot.Matrix.Models;

/// <summary>
/// Информация о ближайшем дне рождении
/// </summary>
/// <param name="nextBirthdayDate">Дата ближайшего дня рождения (этот или след. год)</param>
/// <param name="alreadyInThisYear">Был ли День рождения уже в этом году</param>
/// <param name="totalYears">Количество полных лет с плавающей точкой. Например 23 года и 5 месяцев = 23.41</param>
public readonly struct BirthdayInfo(DateTime nextBirthdayDate, bool alreadyInThisYear, double totalYears)
{
    public readonly DateTime NextBirthdayDate = nextBirthdayDate;
    public readonly bool AlreadyInThisYear = alreadyInThisYear;

    public readonly double TotalYears = totalYears;
    
    public double largesYears { get; } = Math.Floor(totalYears);
}