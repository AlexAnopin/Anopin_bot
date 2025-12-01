using Anopin.TelegramBot.Matrix.Models;
using Anopin.TelegramBot.Matrix.Services.Interfaces;

namespace Anopin.TelegramBot.Matrix.Services.Impl;

public class MatrixCalculator(
    IBirthdayCalculator birthdayCalculator,
    IMatrixMapper matrixMapper,
    IMatrixCreator matrixCreator)
    : IMatrixCalculator
{
    private static readonly int[] Rights = new[] { 2, 3, 5, 6, 10, 11, 13, 18, 19, 20, 21, 22 };

    public EnergyPoint GetBaseEnergyPoint(DateTime birthday, params int[] rightsEnergies)
    {
        int[] energies = rightsEnergies.Length == 0 ? Rights : rightsEnergies;
        double totalYears = GetTotalYears(birthday);
        EnergyPoint[] matrix = CalculateMatrix(birthday);

        if (totalYears < 18)
            totalYears = 18.0;

        int energy;
        EnergyPoint point;
        do
        {
            point = matrix.FirstOrDefault(s => s.IsAge(totalYears));

            if (point.Energy == 0)
                throw new Exception($"bad point at {totalYears}");

            energy = point.Energy;
            totalYears++;
        } while (!energies.Contains(energy));


        return point;
    }

    public EnergyPoint[] CalculateMatrix(DateTime birthday)
    {
        var day = birthday.Day;
        var month = birthday.Month;
        var year = birthday.Year;

        var matrix = matrixCreator.CreateEnergyPoints(day, month, year);
        return matrix;
    }

    public MatrixFull CalculateFullMatrix(EnergyPoint[] radialEnergies)
    {
        var basePoints = matrixMapper.GetBaseEnergies(radialEnergies);
        var socialPoints = matrixMapper.GetSocialPoints(basePoints);
        var personalPoints = matrixMapper.GetPersonalPoints(basePoints);

        var spiritual = matrixMapper.CalculateSpiritualPoint(personalPoints[2], socialPoints[2]);

        var insidePoints = matrixMapper.CalculateInsidePoints(basePoints, socialPoints[2].Point);

        return new MatrixFull(radialEnergies, socialPoints, personalPoints, spiritual, insidePoints);
    }

    private double GetTotalYears(DateTime birthday)
    {
        var birthdayInfo = birthdayCalculator.CalculateBirthdayInfo(birthday);
        double totalYears = birthdayInfo.TotalYears;

        return totalYears;
    }
}