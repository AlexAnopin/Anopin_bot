using Anopin.TelegramBot.Matrix.Services.Impl;
using Anopin.TelegramBot.Matrix.Services.Interfaces;

namespace Anopin.TelegramBot.Matrix;

public static class Registration
{
    public static IServiceCollection AddMatrixServices(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddScoped<IBirthdayCalculator, BirthdayCalculator>();
        serviceCollection.AddScoped<IDateParser, DateParser>();
        serviceCollection.AddScoped<IDateService, DateService>();
        serviceCollection.AddScoped<IMatrixCalculator, MatrixCalculator>();
        serviceCollection.AddScoped<IMatrixCreator, MatrixCreator>();
        serviceCollection.AddScoped<INumberCalculator, MatrixNumberCalculator>();
        serviceCollection.AddScoped<IPluralRule, RussianPluralRule>();
        serviceCollection.AddScoped<IMatrixMapper, MatrixMapper>();
        serviceCollection.AddScoped<IMatrixService, MatrixService>();

        return serviceCollection;
    }
}