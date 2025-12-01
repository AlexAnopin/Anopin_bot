using System.Globalization;
using Anopin.TelegramBot.Matrix.Models;
using Anopin.TelegramBot.Matrix.Services.Impl;
using Anopin.TelegramBot.Matrix.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace Anopin.TelegramBot.Tests;

public class ServicesTests
{
    [TestCase("19.09.1994💞", "19.09.1994")]
    [TestCase("04.08,1999г", "04.08.1999")]
    [TestCase("18.12.1995🤲", "18.12.1995")]
    [TestCase("18.06.1976♥", "18.06.1976")]
    [TestCase("29.02.2000♥️❤️", "29.02.2000")]
    [TestCase("Ой им не пожалуйста 💩 16.11.1983 👽 подписалась 🙀", "16.11.1983")]
    public void Test_CheckIsDateTime_CanParseSomeComments(string input, string rightDate)
    {
        var dateParser = new DateParser();

        Assert.That(dateParser.TryParseDateFromString(rightDate, out var expectedDate), Is.True,
            $"Can not parse expected value: {rightDate}");

        bool parsed = dateParser.TryParseDateFromString(input, out var actualDate);
        Assert.That(parsed, Is.True, $"Can not parse value to date-time: {input}");


        Assert.That(actualDate, Is.EqualTo(expectedDate), $"Date's are not equals: {actualDate} but expected {expectedDate}");
    }

    [TestCase(1, 1)]
    [TestCase(12, 12)]
    [TestCase(15, 15)]
    [TestCase(22, 22)]
    [TestCase(23, 5)]
    [TestCase(31, 4)]
    [TestCase(1975, 22)]
    [TestCase(1999, 10)]
    [TestCase(2001, 3)]
    [TestCase(2020, 4)]
    public void Test_IsNumberCalculator_HasRightValue(int num, int expected)
    {
        var calc = new MatrixNumberCalculator();
        int actual = calc.GetSum(num);
        Assert.That(actual, Is.EqualTo(expected), $"Sum {actual} but expected {expected}");
    }

    [TestCase("15.06.1999", "25-26", 22)]
    [TestCase("07.05.1984", "40-41", 22)]
    [TestCase("09.11.2005", "20-21", 11)]
    [TestCase("23.01.1977", "47-48", 6)]
    [TestCase("31.12.1990", "35-36", 5)]
    [TestCase("03.04.2003", "21-22", 21)]
    public void Test_IsMatrixCalculator_CalculateRightAgeAndEnergyValue(string dateAsString, string expectedAge,
        int expectedEnergy)
    {
        var date = DateTime.Parse(dateAsString, new CultureInfo("ru"));
        var now = new TestDateService(new DateTime(2024, 7, 15));
        var calc = new BirthdayCalculator(now);
        var numCalculator = new MatrixNumberCalculator();
        var matrixCreator = new MatrixCreator(numCalculator);
        var mapper = new MatrixMapper(numCalculator);
        var matrix = new MatrixCalculator(calc, mapper, matrixCreator);

        var info = matrix.GetBaseEnergyPoint(date);
        var ages = info.GetAgesAsInt();
        var energy = info.Energy;

        Assert.That(energy, Is.EqualTo(expectedEnergy), $"For date {dateAsString} energy was {energy}, but expected {expectedEnergy}");
        Assert.That(ages, Is.EqualTo(expectedAge), $"For date {dateAsString} age was {ages}, but expected {expectedAge}");
    }


    [TestCase("01.01.2001", "23-25", 11)]
    [TestCase("01.01.2020", "18-20", 5)]
    [TestCase("27.06.2000", "27-28", 22)]
    public void Test_IsMatrixCalculator_CalculateRightAgeAndEnergyValue2(string dateAsString, string expectedAge,
        int expectedEnergy)
    {
        var date = DateTime.Parse(dateAsString, new CultureInfo("ru"));
        var now = new TestDateService(new DateTime(2024, 7, 23));
        var calc = new BirthdayCalculator(now);
        var numCalculator = new MatrixNumberCalculator();
        var matrixCreator = new MatrixCreator(numCalculator);
        var mapper = new MatrixMapper(numCalculator);
        var matrix = new MatrixCalculator(calc, mapper, matrixCreator);

        var info = matrix.GetBaseEnergyPoint(date);
        var ages = info.GetAgesAsInt();
        var energy = info.Energy;

        Assert.That(energy, Is.EqualTo(expectedEnergy), $"For date {dateAsString} energy was {energy}, but expected {expectedEnergy}");
        Assert.That(ages, Is.EqualTo(expectedAge), $"For date {dateAsString} age was {ages}, but expected {expectedAge}");
    }

    [TestCase("15.06.1999", 24.56)]
    [TestCase("07.05.1984", 39.68)]
    [TestCase("09.11.2005", 18.16)]
    [TestCase("23.01.1977", 46.97)]
    [TestCase("31.12.1990", 33.02)]
    [TestCase("03.04.2003", 20.76)]
    [TestCase("01.01.2001", 23.01)]
    public void Test_IsBirthdayCalculator(string dateAsString, double years)
    {
        var date = DateTime.Parse(dateAsString, new CultureInfo("ru"));
        var now = new TestDateService(new DateTime(2024, 1, 1));
        var calc = new BirthdayCalculator(now);
        var info = calc.CalculateBirthdayInfo(date);
        Assert.That(years, Is.EqualTo(info.TotalYears).Within(0.01d), $"For date {dateAsString} expected: {years} but was: {info.TotalYears}");
    }

    [Test]
    public void TestFullMatrix()
    {
        var now = new TestDateService(new DateTime(2024, 1, 1));
        var dateParser = new DateParser();
        var numberCalculator = new MatrixNumberCalculator();
        var matrixCreator = new MatrixCreator(numberCalculator);
        var matrixMapper = new MatrixMapper(numberCalculator);
        var birthdayCalculator = new BirthdayCalculator(now);
        var calculator = new MatrixCalculator(birthdayCalculator, matrixMapper, matrixCreator);

        ILogger<IMatrixService> logger = new Logger<IMatrixService>(LoggerFactory.Create(b => { }));
        var service = new MatrixService(dateParser,  calculator, new RussianPluralRule(), logger);
        var json = service.CalculateMatrix(new DateRequest("2025.05.04", new[] {1, 2, 3, 4, 5, 6}));
        
        Console.WriteLine(json.Message);
        Assert.That(json.Message, Is.Not.Empty);
    }

    private class TestDateService(DateTime now) : IDateService
    {
        public DateTime Now() => now;
    }
}