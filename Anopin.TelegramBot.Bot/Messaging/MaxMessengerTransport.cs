using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Anopin.TelegramBot.Database.Models;
using Microsoft.Extensions.Options;

namespace Anopin.TelegramBot.Bot.Messaging;

/// <summary>
/// Клиент Bot API MAX (<see href="https://dev.max.ru/docs-api"/>).
/// </summary>
public sealed class MaxMessengerTransport(IHttpClientFactory httpClientFactory, IOptions<MaxBotOptions> optionsAccessor)
    : IMessengerTransport
{
    private readonly MaxBotOptions _options = optionsAccessor.Value;

    private static readonly JsonSerializerOptions JsonWriteOptions = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private HttpClient Client => httpClientFactory.CreateClient("MaxBot");

    public MessengerPlatform Platform => MessengerPlatform.Max;

    public async Task SendMessageAsync(long messengerChatId, string text, BotKeyboard? keyboard, BotParseMode parseMode,
        CancellationToken cancellationToken = default)
    {
        var uri = $"messages?user_id={messengerChatId}";
        var body = BuildMessageBody(text, keyboard, parseMode);
        using var request = new HttpRequestMessage(HttpMethod.Post, uri)
        {
            Content = JsonContent.Create(body, options: JsonWriteOptions)
        };
        await SendAuthorizedAsync(request, cancellationToken);
    }

    public async Task EditMessageTextAsync(long messengerChatId, int messageId, string text, BotKeyboard? keyboard,
        BotParseMode parseMode, CancellationToken cancellationToken = default)
    {
        var uri = $"messages?message_id={messageId}";
        var body = BuildMessageBody(text, keyboard, parseMode);
        using var request = new HttpRequestMessage(HttpMethod.Put, uri)
        {
            Content = JsonContent.Create(body, options: JsonWriteOptions)
        };
        await SendAuthorizedAsync(request, cancellationToken);
    }

    public Task DeleteMessageAsync(long messengerChatId, int messageId, CancellationToken cancellationToken = default) =>
        Task.CompletedTask;

    public async Task AnswerCallbackQueryAsync(string callbackQueryId, CancellationToken cancellationToken = default)
    {
        var uri = $"answers?callback_id={Uri.EscapeDataString(callbackQueryId)}";
        using var request = new HttpRequestMessage(HttpMethod.Post, uri)
        {
            Content = JsonContent.Create(new { }, options: JsonWriteOptions)
        };
        await SendAuthorizedAsync(request, cancellationToken);
    }

    private async Task SendAuthorizedAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        request.Headers.TryAddWithoutValidation("Authorization", _options.AccessToken);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        var response = await Client.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    private static object BuildMessageBody(string text, BotKeyboard? keyboard, BotParseMode parseMode)
    {
        string? fmt = parseMode switch
        {
            BotParseMode.Html => "html",
            BotParseMode.Markdown or BotParseMode.MarkdownV2 => "markdown",
            _ => null
        };

        object? attachments = keyboard == null || keyboard.Rows.Count == 0
            ? null
            : new[]
            {
                new
                {
                    type = "inline_keyboard",
                    payload = new
                    {
                        buttons = keyboard.Rows.Select(row =>
                            row.Select<BotButton, object>(b => b switch
                            {
                                BotCallbackButton cb => new { type = "callback", text = cb.Text, payload = cb.CallbackData },
                                BotUrlButton ub => new { type = "link", text = ub.Text, url = ub.Url },
                                BotSwitchInlineQueryButton si => new { type = "link", text = si.Text, url = "https://max.ru" },
                                _ => throw new InvalidOperationException()
                            }))
                    }
                }
            };

        return new { text, format = fmt, attachments };
    }
}
