using System.Globalization;
using System.Text.RegularExpressions;
using Anopin.TelegramBot.Matrix.Services.Interfaces;

namespace Anopin.TelegramBot.Matrix.Services.Impl;

public partial class DateParser : IDateParser
{
    private const string Pattern = @"\d{1,2}.\d{1,2}.\d{2,4}";

    public bool TryParseDateFromString(string stringInput, out DateTime dateTime)
    {
        dateTime = default;

        var regexMatch = MyRegex().Match(stringInput);

        if (!regexMatch.Success)
            return false;

        var dateAsString = regexMatch.Value;

        foreach (var info in Parser)
            if (DateTime.TryParse(dateAsString, info, out dateTime))
                return true;


        return false;
    }

    private static readonly CultureInfo[] Parser = new CultureInfo[]
    {
        CultureInfo.GetCultureInfoByIetfLanguageTag("ru"),
        CultureInfo.GetCultureInfoByIetfLanguageTag("kz"),
        CultureInfo.GetCultureInfoByIetfLanguageTag("be"),
        CultureInfo.CurrentCulture,
        CultureInfo.InvariantCulture,
    };


    [GeneratedRegex(Pattern)]
    private static partial Regex MyRegex();
}