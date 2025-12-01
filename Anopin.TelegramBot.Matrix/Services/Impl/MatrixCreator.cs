using Anopin.TelegramBot.Matrix.Models;
using Anopin.TelegramBot.Matrix.Services.Interfaces;

namespace Anopin.TelegramBot.Matrix.Services.Impl;

public class MatrixCreator(INumberCalculator numberCalculator) : IMatrixCreator
{
    public EnergyPoint[] CreateEnergyPoints(int dayOfBirth, int monthOfBirth, int yearOfBirth)
    {
        var matrix = new EnergyPoint?[65];
        var dayEnergy = numberCalculator.GetSum(dayOfBirth);
        var monthEnergy = numberCalculator.GetSum(monthOfBirth);
        var yearEnergy = numberCalculator.GetSum(yearOfBirth);

        matrix[0] = new EnergyPoint(0, 1, dayEnergy);
        matrix[64] = new EnergyPoint(79.5, 80, dayEnergy);
        matrix[16] = new EnergyPoint(20, 21, monthEnergy);
        matrix[32] = new EnergyPoint(40, 41, yearEnergy);
        matrix[48] = new EnergyPoint(60, 61, numberCalculator.GetSum(dayEnergy + monthEnergy + yearEnergy));


        for (int i = 8; i < 64;)
        {
            int index = GetNextIndex(i);
            int next = i + index;
            int prev = i - index;

            if (matrix[i] != null)
            {
                i = next + 1;
            }
            else if (matrix[next] == null)
                i = next;
            else
            {
                var before = matrix[prev] ?? throw new Exception($"No value at {prev}");
                var after = matrix[next] ?? throw new Exception($"No value at {next}");
                matrix[i] = CreatePoint(before, after);
                var nextIndex = i - index / 2;
                i = nextIndex;
            }
        }

        return Array.ConvertAll(matrix, p => p!.Value);
    }

    private EnergyPoint CreatePoint(EnergyPoint before, EnergyPoint after)
    {
        var energy = numberCalculator.GetSum(before.Energy + after.Energy);
        double difference = Math.Abs(after.MaxAge - before.MaxAge) / 2;

        int integer = (int) difference;
        double fractional = difference % 1.0d;

        double toMin = fractional >= 0.5 ? 0.5d : 0d;
        double toMaxAge = fractional is > 0 and < 0.5d ? 1.5d : 1d;

        double minAge = before.MinAge + (integer + toMin);
        double maxAge = minAge + toMaxAge;
        return new EnergyPoint(minAge, maxAge, energy);
    }

    private static int GetNextIndex(int currentIndex)
    {
        if (currentIndex % 2 == 1)
            return 1;

        if (currentIndex % 8 == 0)
            return 8;

        return currentIndex % 4 == 0 ? 4 : 2;
    }
}