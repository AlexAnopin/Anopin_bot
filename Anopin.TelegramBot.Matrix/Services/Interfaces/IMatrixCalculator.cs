using Anopin.TelegramBot.Matrix.Models;

namespace Anopin.TelegramBot.Matrix.Services.Interfaces;

/// <summary>
/// Матричный калькулятор. 
/// </summary>
public interface IMatrixCalculator
{
    /// <summary>
    /// Считает энергию и возраст от дня рождения
    /// <see href="https://www.matricasudbi-kalkulator.ru/matrica-sudby.html"/>
    /// </summary>
    /// <param name="birthday">День рождения</param>
    /// <param name="rightsEnergies">Энергии, которые ближе всего совпадают</param>
    /// <returns><see cref="EnergyPoint"/></returns>
    EnergyPoint GetBaseEnergyPoint(DateTime birthday, params int[] rightsEnergies);


    /// <summary>
    /// Считает матрицу судьбы :)
    /// </summary>
    /// <param name="birthday"></param>
    /// <returns></returns>
    EnergyPoint[] CalculateMatrix(DateTime birthday);

    /// <summary>
    /// Считает полную матрицу
    /// </summary>
    /// <param name="radialEnergies">Все точки по кругу</param>
    /// <returns></returns>
    MatrixFull CalculateFullMatrix(EnergyPoint[] radialEnergies);
}