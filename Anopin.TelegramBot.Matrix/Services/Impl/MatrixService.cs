using System.Text.Json;
using System.Text.Json.Serialization;
using Anopin.TelegramBot.Matrix.Models;
using Anopin.TelegramBot.Matrix.Services.Interfaces;

namespace Anopin.TelegramBot.Matrix.Services.Impl;

public class MatrixService(
    IDateParser dateParser,
    IMatrixCalculator matrixCalculator,
    IPluralRule pluralRule,
    ILogger<IMatrixService> logger
) : IMatrixService
{
    private static readonly string[] AgesNames = new string[] {"год", "года", "лет"};


    public MessageResponse CalculateNearEnergyPoint(DateRequest request)
    {
        if (request.e == null || request.e.Length == 0)
            return new MessageResponse("Не заполнен массив e.", true);

        if (!dateParser.TryParseDateFromString(request.date, out var birthday))
            return new MessageResponse("Не верный формат. Попробуй в формате: дд.мм.год", false);

        try
        {
            EnergyPoint energyPoint = matrixCalculator.GetBaseEnergyPoint(birthday, request.e);
            var ages = energyPoint.GetAgesAsDouble();
            var agesName = pluralRule.GetPluralWord(energyPoint.MaxAge, AgesNames);
            return new MessageResponse(ages + " " + agesName, false);
        }
        catch (Exception e)
        {
            logger.LogError(e, "Error when matrix calculation.");
            return new MessageResponse("Не удалось :(", true);
        }
    }

    public MessageResponse CalculateMatrix(DateRequest request)
    {
        if (!dateParser.TryParseDateFromString(request.date, out var birthday))
            return new MessageResponse("Не верный формат. Попробуй в формате: дд.мм.год", false);

        try
        {
            var energies = matrixCalculator.CalculateMatrix(birthday);
            var fullMatrix = matrixCalculator.CalculateFullMatrix(energies);
            return new MessageResponse(JsonSerializer.Serialize(fullMatrix), false);
        }
        catch (Exception e)
        {
            logger.LogError(e, "Error from full matrix");
            return new MessageResponse("Не удалось :(", true);
        }
    }
}