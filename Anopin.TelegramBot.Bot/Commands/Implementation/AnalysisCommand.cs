using System.Text;
using System.Text.RegularExpressions;
using Anopin.TelegramBot.Bot.Commands.Interfaces;
using Anopin.TelegramBot.Bot.Factories.Interfaces;
using Anopin.TelegramBot.Bot.Services.Interfaces;
using Anopin.TelegramBot.Bot.Utilities;
using Anopin.TelegramBot.Database.Interfaces;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace Anopin.TelegramBot.Bot.Commands.Implementation;

public class AnalysisCommand(
    ITelegramBotClient botClient,
    IAnalysisRepository analysisRepository,
    IButtonUrlFactory urlFactory) : ICallbackCommand
{
    public async Task ExecuteFromCallback(CallbackQuery callback, CancellationToken cancellationToken = default)
    {
        if (callback.Message is not { } message)
            return;

        string callbackData = callback.Data.OrEmpty();
        string pattern = @"(?<=:)(\d+)";

        Match match = Regex.Match(callbackData, pattern);

        if (!match.Success)
            return;

        var analysisId = int.Parse(match.Groups[0].Value);
        var analysis = await analysisRepository.GetAsync(analysisId, cancellationToken);
        if (analysis == null)
            return;

        var textMessage = analysis.FullText;
        var reply = new InlineKeyboardMarkup();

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

            reply.AddButton(keyboardButton).AddNewRow();
        }


        reply.AddButton("Назад", BotCommands.ListServices);


        await botClient.EditMessageText(message.Chat, message.MessageId, textMessage, ParseMode.Html,
            replyMarkup: reply,
            cancellationToken: cancellationToken);
    }

    // Эту команду нельзя запустить через сообщение, только через кнопки (так как передается ID услуги).
    public Task ExecuteFromMessage(Message message, CancellationToken cancellationToken) => Task.CompletedTask;
}