using Anopin.TelegramBot.Matrix.Models;
using Anopin.TelegramBot.Matrix.Services.Interfaces;

namespace Anopin.TelegramBot.Matrix.Services.Impl;

public class MatrixMapper(INumberCalculator numberCalculator) : IMatrixMapper
{
    private static readonly Dictionary<string, Func<EnergyPoint[], int>> Litters = new()
    {
        ["Муж"] = ep => ep[1].Energy + ep[5].Energy,
        ["Жен"] = ep => ep[7].Energy + ep[3].Energy,

        ["Небо"] = ep => ep[2].Energy + ep[6].Energy,
        ["Земля"] = ep => ep[0].Energy + ep[4].Energy,
    };

    private static readonly Dictionary<string, Func<MatrixPoint[], EnergyPoint[], int>> FullLitters = new()
    {
        ["Д"] = (_, e) => e[0].Energy + e[2].Energy + e[4].Energy + e[6].Energy,
        ["Й"] = (m, e) => e[0].Energy + m[1].Point,
        ["Н"] = (m, e) => e[0].Energy + m[2].Point,
        ["С"] = (m, _) => m[1].Point + m[2].Point,
        ["Т"] = (m, _) => m[1].Point + m[0].Point,
        ["Л"] = (m, e) => m[1].Point + e[4].Energy,
        ["К"] = (m, e) => e[2].Energy + m[1].Point,
        ["М"] = (m, e) => m[1].Point + e[6].Energy,
        ["Н1"] = (m, e) => e[2].Energy + m[7].Point,
        ["Н2"] = (m, e) => m[6].Point + e[4].Energy,
        ["Н3"] = (m, e) => m[8].Point + e[6].Energy,
        ["С1"] = (m, _) => m[1].Point + m[7].Point,
        ["Ж1"] = (m, e) => m[0].Point + e[3].Energy,
        ["Ж2"] = (m, e) => e[3].Energy + m[13].Point,
        ["З1"] = (m, e) => e[7].Energy + m[0].Point,
        ["З2"] = (m, e) => e[7].Energy + m[15].Point,
        ["Е1"] = (m, e) => e[1].Energy + m[0].Point,
        ["Е2"] = (m, e) => e[1].Energy + m[17].Point,
        ["И1"] = (m, e) => m[0].Point + e[5].Energy,
        ["И2"] = (m, e) => e[5].Energy + m[19].Point,
        ["М1"] = (m, _) => m[8].Point + m[6].Point,
        ["М2"] = (m, _) => m[8].Point + m[21].Point,
        ["Л1"] = (m, _) => m[6].Point + m[21].Point,
    };

    public EnergyPoint[] GetBaseEnergies(EnergyPoint[] energyPoints)
    {
        EnergyPoint[] basePoints = new EnergyPoint[8];
        for (var i = 0; i < 8; i++)
        {
            int index = i * 8;
            basePoints[i] = energyPoints[index];
        }

        return basePoints;
    }


    public MatrixPoint[] GetSocialPoints(EnergyPoint[] basePoints)
    {
        var points = CalculateThreePoints("Муж", "Жен", basePoints);

        return new MatrixPoint[]
        {
            new MatrixPoint("М", points[0]),
            new MatrixPoint("Ж", points[1]),
            new MatrixPoint("Общая соц.", points[2]),
        };
    }

    public MatrixPoint[] GetPersonalPoints(EnergyPoint[] basePoints)
    {
        var points = CalculateThreePoints("Небо", "Земля", basePoints);


        return new MatrixPoint[]
        {
            new MatrixPoint("Небо", points[0]),
            new MatrixPoint("Земля", points[1]),
            new MatrixPoint("Общая лич.", points[2]),
        };
    }

    public MatrixPoint CalculateSpiritualPoint(MatrixPoint personal, MatrixPoint social)
    {
        var sum = personal.Point + social.Point;
        var point = numberCalculator.GetSum(sum);

        return new MatrixPoint("Дух.", point);
    }

    public MatrixPoint[] CalculateInsidePoints(EnergyPoint[] basePoints, int d1Point)
    {
        MatrixPoint[] insidePoints = new MatrixPoint[24];
        insidePoints[0] = new MatrixPoint("Д1", d1Point);

        int i = 1;
        foreach (var pair in FullLitters)
        {
            var point = pair.Value(insidePoints, basePoints);
            var sum = numberCalculator.GetSum(point);
            insidePoints[i] = new MatrixPoint(pair.Key, sum);

            i++;
        }

        return insidePoints;
    }

    private int[] CalculateThreePoints(string literFirst, string literSecond, EnergyPoint[] basePoints)
    {
        int firstPoint = Litters[literFirst](basePoints);
        int secondPoint = Litters[literSecond](basePoints);

        int first = numberCalculator.GetSum(firstPoint);
        int second = numberCalculator.GetSum(secondPoint);
        int sum = numberCalculator.GetSum(first + second);

        return new[] {first, second, sum};
    }
}