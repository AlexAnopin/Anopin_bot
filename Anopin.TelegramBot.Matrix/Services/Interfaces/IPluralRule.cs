namespace Anopin.TelegramBot.Matrix.Services.Interfaces;

public interface IPluralRule
{
    string GetPluralWord(double number, params string[] variants);
}