using Anopin.TelegramBot.Matrix.Models;

namespace Anopin.TelegramBot.Matrix.Services.Interfaces;

public interface IMatrixService
{
    MessageResponse CalculateNearEnergyPoint(DateRequest request);
    MessageResponse CalculateMatrix(DateRequest request);
}