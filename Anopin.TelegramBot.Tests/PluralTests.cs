using Anopin.TelegramBot.Matrix.Services.Impl;

namespace Anopin.TelegramBot.Tests;

public class PluralTests
{
    [Test]
    [TestCase(1, "one", "few", "one")]
    [TestCase(2, "one", "few", "few")]
    [TestCase(5, "one", "few", "few")]
    [TestCase(11, "one", "few", "few")]
    [TestCase(21, "one", "few", "one")]
    [TestCase(22, "one", "few", "few")]
    [TestCase(111, "one", "few", "few")]
    [TestCase(112, "one", "few", "few")]
    [TestCase(1001, "one", "few", "one")]
    [TestCase(1002, "one", "few", "few")]
    [TestCase(-1, "one", "few", "one")]
    [TestCase(0.5, "one", "few", "few")]
    [TestCase(1.1, "one", "few", "one")]
    [TestCase(2.5, "one", "few", "few")]
    public void GetPluralCategory_Tests(double number, string one, string few, string expected)
    {
        var pluralRules = new RussianPluralRule();
        string result = pluralRules.GetPluralWord(number, one, few);
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    [TestCase(1, "one", "few", "many", "other", "one")]
    [TestCase(2, "one", "few", "many", "other", "few")]
    [TestCase(5, "one", "few", "many", "other", "many")]
    [TestCase(11, "one", "few", "many", "other", "many")]
    [TestCase(21, "one", "few", "many", "other", "one")]
    [TestCase(22, "one", "few", "many", "other", "few")]
    [TestCase(111, "one", "few", "many", "other", "many")]
    [TestCase(112, "one", "few", "many", "other", "many")]
    [TestCase(1001, "one", "few", "many", "other", "one")]
    [TestCase(1002, "one", "few", "many", "other", "few")]
    [TestCase(-1, "one", "few", "many", "other", "one")]
    [TestCase(0.5, "one", "few", "many", "other", "many")]
    [TestCase(1.1, "one", "few", "many", "other", "one")]
    [TestCase(2.5, "one", "few", "many", "other", "few")]
    public void GetPluralCategory_WithManyAndOther_Tests(double number, string one, string few, string many,
        string other, string expected)
    {
        var pluralRules = new RussianPluralRule();
        string result = pluralRules.GetPluralWord(number, one, few, many, other);
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    [TestCase(1)]
    [TestCase(21)]
    [TestCase(31)]
    [TestCase(41)]
    [TestCase(51)]
    [TestCase(61)]
    public void Test_PluralYearsOnlyOne(double year)
    {
        var pluralRules = new RussianPluralRule();
        string result = pluralRules.GetPluralWord(year, "год", "года", "лет");
        Assert.That(result, Is.EqualTo("год"));
    }

    [Test]
    [TestCase(2.5)]
    [TestCase(3.5)]
    [TestCase(22.5)]
    [TestCase(23.5)]
    [TestCase(32.5)]
    [TestCase(33.5)]
    [TestCase(42.5)]
    [TestCase(43.5)]
    [TestCase(52.5)]
    [TestCase(53.5)]
    [TestCase(62.5)]
    [TestCase(63.5)]
    [TestCase(64)]
    [TestCase(72)]
    [TestCase(73)]
    [TestCase(73.5)]
    public void Test_PluralYearsOnlyFew(double year)
    {
        var pluralRules = new RussianPluralRule();
        string result = pluralRules.GetPluralWord(year, "год", "года", "лет");
        Assert.That(result, Is.EqualTo("года"));
    }


    [Test]
    [TestCase(5)]
    [TestCase(6)]
    [TestCase(7.5)]
    [TestCase(8.5)]
    [TestCase(10)]
    [TestCase(11)]
    [TestCase(12.5)]
    [TestCase(13.5)]
    [TestCase(15)]
    [TestCase(16)]
    [TestCase(17.5)]
    [TestCase(18.5)]
    [TestCase(20)]
    [TestCase(25)]
    [TestCase(26)]
    [TestCase(27.5)]
    [TestCase(28.5)]
    [TestCase(30)]
    [TestCase(35)]
    [TestCase(36)]
    [TestCase(37.5)]
    [TestCase(38.5)]
    [TestCase(40)]
    [TestCase(45)]
    [TestCase(46)]
    [TestCase(47.5)]
    [TestCase(48.5)]
    [TestCase(50)]
    [TestCase(55)]
    [TestCase(56)]
    [TestCase(57.5)]
    [TestCase(58.5)]
    [TestCase(60)]
    [TestCase(65.5)]
    [TestCase(67)]
    [TestCase(68)]
    [TestCase(69.5)]
    [TestCase(70.5)]
    [TestCase(75)]
    [TestCase(76.5)]
    [TestCase(77.5)]
    [TestCase(79)]
    [TestCase(80)]
    public void Test_PluralYearsOnlyMany(double year)
    {
        var pluralRules = new RussianPluralRule();
        string result = pluralRules.GetPluralWord(year, "год", "года", "лет");
        Assert.That(result, Is.EqualTo("лет"));
    }
}