using Anopin.TelegramBot.Commands.Base;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Utilities;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace Anopin.TelegramBot.Commands.Implementation;

public class ServicesCommand(ITelegramBotClient botClient, IAnalysisRepository analysisRepository)
    : CallbackCommandBase(botClient)
{
    protected override Task<string> GetMessageText(Message? data, CancellationToken cancellationToken)
    {
        const string textMessage = "Популярные предложения, которые помогут тебе разобраться в себе:";
        return Task.FromResult(textMessage);
    }

    protected override async Task<InlineKeyboardMarkup> GetReplyMarkup(Message message, CancellationToken cancellationToken)
    {
        var analyses = await analysisRepository.GetAsync();
        var replyKeyboard =
            analyses.CreateMarkup(func: a =>
                InlineKeyboardButton.WithCallbackData(a.Name, $"{BotCommands.Analysis}:{a.Id}"));

        
        replyKeyboard.AddNewRow()
            .AddButton(InlineKeyboardButton.WithUrl("Связаться со мной", @"https://t.me/anopinacolada"))
            .AddNewRow()
            .AddButton(InlineKeyboardButton.WithSwitchInlineQuery("Поделиться ботом", "Бот нумеролога Анопиной Юлии"))
            .AddNewRow()
            .AddButton("В начало", BotCommands.Start);

        return replyKeyboard;
    }
}