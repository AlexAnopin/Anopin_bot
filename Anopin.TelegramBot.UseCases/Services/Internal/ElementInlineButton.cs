using System.Text.Json;
using Anopin.TelegramBot.Database.Models;

namespace Anopin.TelegramBot.UseCases.Services.Internal;

internal sealed class ElementInlineButton(string buttonText, string buttonData)
{
    public string ButtonText { get; init; } = buttonText;
    public string ButtonData { get; init; } = buttonData;

    public string GetValue() => JsonSerializer.Serialize(this, JsonSerializerOptions.Default);
}