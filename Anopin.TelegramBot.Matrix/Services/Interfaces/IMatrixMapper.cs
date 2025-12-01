using Anopin.TelegramBot.Matrix.Models;

namespace Anopin.TelegramBot.Matrix.Services.Interfaces;

public interface IMatrixMapper
{
    EnergyPoint[] GetBaseEnergies(EnergyPoint[] energyPoints);
    MatrixPoint[] GetSocialPoints(EnergyPoint[] basePoints);
    MatrixPoint[] GetPersonalPoints(EnergyPoint[] basePoints);
    MatrixPoint CalculateSpiritualPoint(MatrixPoint personal, MatrixPoint social);
    MatrixPoint[] CalculateInsidePoints(EnergyPoint[] basePoints, int d1Point);
}