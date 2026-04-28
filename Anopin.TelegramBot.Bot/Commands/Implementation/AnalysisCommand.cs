using System.Text;
using System.Text.RegularExpressions;
using Anopin.TelegramBot.Bot.Commands.Interfaces;
using Anopin.TelegramBot.Bot.Factories.Interfaces;
using Anopin.TelegramBot.Bot.Messaging;
using Anopin.TelegramBot.Bot.Utilities;
using Anopin.TelegramBot.Database.Interfaces;
using Telegram.Bot.Types.ReplyMarkups;

namespace Anopin.TelegramBot.Bot.Commands.Implementation;

public class AnalysisCommand(
    IAnalysisRepository analysisRepository,
    IButtonUrlFactory urlFactory) : ICallbackCommand
{
    public async Task ExecuteFromCallback(MessengerDispatchContext ctx, MessengerInboundCallback callback,
        CancellationToken cancellationToken = default)
    {
        string callbackData = callback.Data.OrEmpty();
        const string pattern = @"(?<=:)(\d+)";

        Match match = Regex.Match(callbackData, pattern);

        if (!match.Success)
            return;

        var analysisId = long.Parse(match.Groups[1].Value);
        var analysis = await analysisRepository.GetAsync(analysisId, cancellationToken);
        if (analysis == null)
            return;

        var textMessage = analysis.FullText;
        var kb = new BotKeyboard();

        if (!string.IsNullOrEmpty(analysis.Link))
        {
            var prefilledSb = new StringBuilder();
            prefilledSb.AppendLine("Здравствуйте!")
                .Append("Пишу вам из Бота ЭНА, я хочу заказать разбор **")
                .Append(analysis.Name)
                .Append("**");

            var keyboardButton =
                urlFactory.GenerateLinkWithPrefilledText("Для заказа нажми сюда", analysis.Link,
                    prefilledSb.ToString());

            kb.Add(new BotUrlButton(keyboardButton.Text, keyboardButton.Url ?? ""));
            kb.NewRow();
        }

        kb.Add(new BotCallbackButton("Назад", BotCommands.ListServices));

        await ctx.Transport.EditMessageTextAsync(callback.MessengerChatId, callback.MessageId, textMessage, kb,
            BotParseMode.Html, cancellationToken);
    }

    public Task ExecuteFromMessage(MessengerDispatchContext ctx, MessengerInboundMessage message,
        CancellationToken cancellationToken) =>
        Task.CompletedTask;
}
