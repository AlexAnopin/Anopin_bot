namespace Anopin.TelegramBot.Web.PageModels;

public class ActionsModel
{
    public required string AspPage { get; set; }

    public object? AspRouteId { get; set; }

    public required string BootstrapIconClass { get; set; }

    public required string ActionName { get; set; }
}