using Anopin.TelegramBot.Bot.Services.Interfaces;

namespace Anopin.TelegramBot.Bot.Services;

public class MarkdownEscape : IMarkdownEscape
{
    // In all other places characters '_', '*', '[', ']', '(', ')', '~', '`', '>', '#', '+', '-', '=', '|', '{', '}', '.', '!' must be escaped with the preceding character '\'.
    private static readonly char[] EscapeChars = new char[]
        {'_', '*', '[', ']', '(', ')', '~', '`', '>', '#', '+', '-', '=', '|', '{', '}', '.', '!'};

    private readonly Dictionary<string, string> _cachedMessages = new(128);

    public string EscapeMarkdown(string message)
    {
        if (_cachedMessages.TryGetValue(message, out var escape))
            return escape;


        escape = EscapeCharacters(message);
        _cachedMessages[message] = escape;
        return escape;
    }

    private string EscapeCharacters(string message)
    {
        char[] characters = message.ToCharArray();
        List<char> newText = [..characters];

        for (int i = characters.Length - 1; i >= 0; i--)
        {
            char character = characters[i];
            if (!EscapeChars.Contains(character))
                continue;

            int n = i - 1;
            if (n >= 0 && characters[n] == '\\')
                newText.RemoveAt(n);
            else
                newText.Insert(i, '\\');
        }

        return string.Concat(newText);
    }
}