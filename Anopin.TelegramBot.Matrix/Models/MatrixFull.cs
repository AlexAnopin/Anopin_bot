namespace Anopin.TelegramBot.Matrix.Models;

/// <summary>
/// Полная круговая матрица
/// </summary>
public readonly struct MatrixFull(
    EnergyPoint[] radialPoints,
    MatrixPoint[] socialPoints,
    MatrixPoint[] personalPoints,
    MatrixPoint spiritualPoints,
    MatrixPoint[] insidePoints)
{
    /// <summary>
    /// Точки матрицы по кругу (от 0 до 80 лет)
    /// </summary>
    public EnergyPoint[] RadialPoints { get; } = radialPoints;


    /// <summary>
    /// Социальное предназначение (3 точки)
    /// <remarks>
    /// Точка М = Е + И;
    /// Точка Ж = З + Ж;
    /// Точка Общ = М + Ж
    /// </remarks>
    /// </summary>
    public MatrixPoint[] SocialPoints { get; } = socialPoints;

    /// <summary>
    /// Личное предназначение (3 точки)
    /// <remarks>
    /// Точка Небо = А + В;
    /// Точка Земля = Б + Г;
    /// Общая точка = Небо + Земля
    /// </remarks>
    /// </summary>
    public MatrixPoint[] PersonalPoints { get; } = personalPoints;


    /// <summary>
    /// Духовное предназначение (1 точка)
    /// <remarks>
    /// Точка = Общая точка (соц) + Общая точка (личн)
    /// </remarks>
    /// </summary>
    public MatrixPoint SpiritualPoints { get; } = spiritualPoints;

    /// <summary>
    /// Точки внутри матрицы (24 точки)
    /// <remarks>
    /// Д1 = Общая (Соц)
    /// Д = А + Б + В + Г
    /// Й = А + Д
    /// Н = А + Й
    /// С = Д + Й
    /// Т = Д + Д1
    /// Л = Д + В
    /// К = Б + Д
    /// М = Д + Г
    /// Н1 = Б + К
    /// Н2 = Л + В
    /// Н3 = М + Г
    /// С1 = Д + К
    /// Ж1 = Д1 + Ж
    /// Ж2 = Ж + Ж1
    /// З1 = З + Д1
    /// З2 = З + З1
    /// Е1 = Е + Д1
    /// Е2 = Е + Е1
    /// И1 = Д1 + И
    /// И2 = И + И1
    /// М1 = М + Л
    /// М2 = М + М1
    /// Л1 = Л + М1
    /// </remarks>
    /// </summary>
    public MatrixPoint[] InsidePoints { get; } = insidePoints;
}