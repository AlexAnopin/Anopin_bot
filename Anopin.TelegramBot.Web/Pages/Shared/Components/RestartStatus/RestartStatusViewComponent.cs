using Anopin.TelegramBot.Bot.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Anopin.TelegramBot.Web.Pages.Shared.Components.RestartStatus;

public class RestartStatusViewComponent(IRestartService restartService)
    : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        var time = restartService.TimeUntilRestart;
        return View(time);
    }
}