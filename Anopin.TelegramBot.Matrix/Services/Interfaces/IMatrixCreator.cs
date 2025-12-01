using Anopin.TelegramBot.Matrix.Models;

namespace Anopin.TelegramBot.Matrix.Services.Interfaces;

public interface IMatrixCreator
{
    /// <summary>
    /// Создать матрицу по дню рождения
    /// </summary>
    /// <param name="dayOfBirth">День когда родился</param>
    /// <param name="monthOfBirth">Месяц когда родился</param>
    /// <param name="yearOfBirth">Год когда родился</param>
    /// <returns></returns>
    EnergyPoint[] CreateEnergyPoints(int dayOfBirth, int monthOfBirth, int yearOfBirth);
}