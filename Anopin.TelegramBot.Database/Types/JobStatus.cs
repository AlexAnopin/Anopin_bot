namespace Anopin.TelegramBot.Database.Models;

public enum JobStatus : int
{
    Created = 0,
    Running = 1,
    Queued = 2,
    Paused = 3,
    Completed = 4,
    Exception = 5,
}