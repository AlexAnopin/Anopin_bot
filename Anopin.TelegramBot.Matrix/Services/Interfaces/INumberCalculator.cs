namespace Anopin.TelegramBot.Matrix.Services.Interfaces;

public interface INumberCalculator
{
    /// <summary>
    /// Считает правильную сумму числа
    /// </summary>
    /// <param name="number"></param>
    /// <returns></returns>
    int GetSum(int number);
}