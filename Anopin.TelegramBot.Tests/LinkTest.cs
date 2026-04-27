using System.Text;
using System.Web;

namespace Anopin.TelegramBot.Tests;

public class LinkTest
{
    [Test]
    public void TestLink()
    {
        var prefilledSb = new StringBuilder();
        prefilledSb.AppendLine("Здравствуйте!")
            .Append("Пишу вам из Бота ЭНА, я хочу заказать разбор **")
            .Append("финансы")
            .Append("**");

        var encodeText = HttpUtility.HtmlEncode(prefilledSb.ToString());
        var uri = new UriBuilder("https://t.me/anopinacolada");
        if (uri.Host == "t.me")
        {
            var path = uri.Path[1..];
            uri = new UriBuilder($"tg://msg?text={encodeText}&to=@{path}");
        }
        else
        {
            uri.Query += ($"&text={prefilledSb}");
        }

        Console.WriteLine(uri.ToString());
    }
}