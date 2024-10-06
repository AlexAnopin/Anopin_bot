namespace Anopin.TelegramBot.Models;

public class CustomPipelineResult(bool isExecuted, string? nextCommand)
{
    public bool IsExecuted { get; } = isExecuted;

    public string? NextCommand { get; } = nextCommand;
}