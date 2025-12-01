using Anopin.TelegramBot.Matrix.Services.Interfaces;

namespace Anopin.TelegramBot.Matrix.Services.Impl;

public class RussianPluralRule : IPluralRule
{
    public string GetPluralWord(double number, params string[] variants)
    {
        if (variants.Length < 2)
            throw new ArgumentException("At least two categories (one and few) are required.");

        string one = variants[0];
        string few = variants[1];
        string many = variants.Length > 2 ? variants[2] : few;
        string other = variants.Length > 3 ? variants[3] : many;
        
        
        
        int intNumber = (int) Math.Abs(number);
        if (intNumber % 100 >= 11 && intNumber % 100 <= 14)
            return many;

        return (intNumber % 10) switch
        {
            1 => one,
            >= 2 and <= 4 => few,
            _ => many
        };
    }
}