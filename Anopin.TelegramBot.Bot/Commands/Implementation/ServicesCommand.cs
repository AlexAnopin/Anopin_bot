using Anopin.TelegramBot.Bot.Commands.Base;
using Anopin.TelegramBot.Bot.Messaging;
using Anopin.TelegramBot.Bot.Utilities;
using Anopin.TelegramBot.Database.Interfaces;
using Telegram.Bot.Types.ReplyMarkups;

namespace Anopin.TelegramBot.Bot.Commands.Implementation;

public class ServicesCommand(IAnalysisRepository analysisRepository) : CallbackCommandBase
{
    protected override Task<string> GetMessageText(MessengerInboundMessage? data, CancellationToken cancellationToken)
    {
        const string textMessage = "Популярные предложения, которые помогут тебе разобраться в себе:";
        return Task.FromResult(textMessage);
    }

    protected override async ValueTask<BotKeyboard?> GetReplyMarkup(MessengerInboundMessage message,
        CancellationToken cancellationToken)
    {
        var analyses = await analysisRepository.GetAsync();
        var replyKeyboard = BotKeyboard.CreateMarkup(analyses, a =>
            new BotCallbackButton(a.Name, $"{BotCommands.Analysis}:{a.Id}"));

        replyKeyboard.NewRow()
            .Add(new BotUrlButton("ОБУЧЕНИЕ", @"https://taplink.cc/anopina/p/e8a1eb"))
            .NewRow()
            .Add(new BotSwitchInlineQueryButton("Поделиться ботом", "Бот нумеролога Анопиной Юлии"));

        return replyKeyboard;
    }
}
