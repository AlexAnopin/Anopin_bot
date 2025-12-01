using Anopin.TelegramBot.Matrix.Services.Interfaces;

namespace Anopin.TelegramBot.Matrix.Services.Impl;

public class DateService : IDateService
{
    public DateTime Now() => DateTime.Now;

    public DateTime Today() => DateTime.Today;
}