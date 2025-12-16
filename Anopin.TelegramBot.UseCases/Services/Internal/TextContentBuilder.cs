using System.Text;
using Anopin.TelegramBot.Database.Models;
using Anopin.TelegramBot.UseCases.Services.Interfaces;

namespace Anopin.TelegramBot.UseCases.Services.Internal;

internal sealed class TextContentBuilder : IContentBuilder
{
    private readonly StringBuilder _stringBuilder = new StringBuilder();

    public IContentBuilder Clear()
    {
        _stringBuilder.Clear();
        return this;
    }


    public IContentBuilder Append(string content)
    {
        _stringBuilder.Append(content);
        return this;
    }

    public NotificationType GetNotificationType() => NotificationType.Text;

    public string Build() => _stringBuilder.ToString();
}