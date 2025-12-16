using Anopin.TelegramBot.Bot.Services.Interfaces;
using Microsoft.Extensions.Options;
using Telegram.Bot.Types;

namespace Anopin.TelegramBot.Bot.Services;

public sealed class BotInfo(IOptions<BotOptions> options) : IBotInfoSetter
{
    public User? BotUser { get; private set; }
    public ChatFullInfo? ChannelInfo { get; private set; }
    public string GroupName => options.Value.GroupName;
    public void SetBot(User botUser) => BotUser = botUser;
    public void SetChannel(ChatFullInfo chatFullInfo) => ChannelInfo = chatFullInfo;
}