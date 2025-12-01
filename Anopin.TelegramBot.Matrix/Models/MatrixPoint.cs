namespace Anopin.TelegramBot.Matrix.Models;

/// <summary>
/// Точка на матрице
/// </summary>
/// <param name="liter">Литера точки (обозначение)</param>
/// <param name="point">Значение в точке</param>
public readonly struct MatrixPoint(string liter, int point)
{
    /// <summary>
    /// Обозначение точки (литера, буква)
    /// </summary>
    public string Liter { get; } = liter;

    /// <summary>
    /// Значение в этой точке
    /// </summary>
    public int Point { get; } = point;
}