using System.Text.Json;
using Anopin.TelegramBot.Database.Models;
using Anopin.TelegramBot.UseCases.Services.Interfaces;

namespace Anopin.TelegramBot.UseCases.Services.Internal;

internal sealed class FileContentBuilder(NotificationType type) : IContentBuilder
{
    private readonly List<string> _files = new List<string>(4);

    public IContentBuilder Clear()
    {
        _files.Clear();
        return this;
    }

    public IContentBuilder Append(string content)
    {
        if (File.Exists(content) && !_files.Contains(content))
            _files.Add(content);

        return this;
    }

    public NotificationType GetNotificationType() => type;

    public string Build() =>
        JsonSerializer.Serialize(_files, JsonSerializerOptions.Default);
}