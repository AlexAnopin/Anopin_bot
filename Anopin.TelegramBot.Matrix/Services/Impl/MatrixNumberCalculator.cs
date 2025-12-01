using Anopin.TelegramBot.Matrix.Services.Interfaces;

namespace Anopin.TelegramBot.Matrix.Services.Impl;

public class MatrixNumberCalculator : INumberCalculator
{
    /// <summary>
    /// Реализация для матрицы. Число не может быть больше 22.
    /// Если больше - возвращает сумму всех цифр.
    /// </summary>
    /// <param name="number">Любое число > 0</param>
    /// <returns>Число не более 22</returns>
    public int GetSum(int number)
    {
        while (number > 22)
        {
            int sum = 0;
            int currentNumber = number;
            while (currentNumber > 0)
            {
                sum += currentNumber % 10;
                currentNumber /= 10;
            }

            number = sum;
        }

        return number;
    }
}