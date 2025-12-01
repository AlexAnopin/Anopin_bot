namespace Anopin.TelegramBot.Matrix.Models;

/// <summary>
/// Точка на матрице судьбы
/// </summary>
/// <param name="year">Кол-во лет</param>
/// <param name="energy">Энергия</param>
public readonly struct EnergyPoint(double minYear, double maxYear, int energy)
{
    /// <summary>
    /// Энергия в выбранной точке (по годам)
    /// </summary>
    public int Energy { get; } = energy;

    /// <summary>
    /// Нижняя граница возраста
    /// </summary>
    public double MinAge { get; } = minYear;

    /// <summary>
    /// Верхняя граница возраста.
    /// <remarks>
    /// В зависимости от точки на матрице, возраст может быть 0, 5, 10, 15 ... и т.д. (тогда MinAge и MaxAge будут совпадать)
    /// Либо могут быть границами, например 2-3, 3-4, 4-5 ... и т.д.
    /// </remarks>
    /// </summary>
    public double MaxAge { get; } = maxYear;

    /// <summary>
    /// Входит ли возраст в границы точки
    /// </summary>
    /// <param name="age">Возраст</param>
    /// <returns>Возвращает true, age принадлежит [MinAge;MaxAge) </returns>
    public bool IsAge(double age) => MinAge <= age && age < MaxAge;

    /// <summary>
    /// Получить границы возраста как строку.
    /// </summary>
    /// <returns>Возвращает границы возраста через -, либо число</returns>
    public string GetAgesAsInt() => $"{(int)MinAge}-{(int)MaxAge}";
    
    public string GetAgesAsDouble() => $"{MinAge}-{MaxAge}";

    public override string ToString() => $"{nameof(EnergyPoint)}: Age: {GetAgesAsDouble()} ({GetAgesAsInt()}), Energy: {Energy}";


    private static string FormatAge(double age)
    {
        double fractional = age % 1.0d;
        return age.ToString(fractional > 0 ? "F1" : "F0");
    }
}