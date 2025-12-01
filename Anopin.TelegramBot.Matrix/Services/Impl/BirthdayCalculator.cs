using Anopin.TelegramBot.Matrix.Models;
using Anopin.TelegramBot.Matrix.Services.Interfaces;

namespace Anopin.TelegramBot.Matrix.Services.Impl;

public sealed class BirthdayCalculator(IDateService dateService) : IBirthdayCalculator
{
    public BirthdayInfo CalculateBirthdayInfo(DateTime birthday)
    {
        var now = dateService.Now();
        int currentYear = now.Year;
        double years = (now - birthday).TotalDays / 365d;
        
        bool alreadyWas = now.Month > birthday.Month || now.Month == birthday.Month && now.Day >= birthday.Day;
        if (alreadyWas) 
            currentYear++;

        // fix 29/02 bug
        int day = Math.Min(birthday.Day, DateTime.DaysInMonth(currentYear, birthday.Month));
        var nextBirthday = new DateTime(currentYear, birthday.Month, day);
        var info = new BirthdayInfo(nextBirthday, alreadyWas, years);

        return info;
    }
}