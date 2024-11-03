namespace Anopin.TelegramBot.Database.Interfaces;

public interface ITrackableEntry : IEntry
{
    DateTime CreatedAt { get; set; }

    DateTime UpdatedAt { get; set; }
}