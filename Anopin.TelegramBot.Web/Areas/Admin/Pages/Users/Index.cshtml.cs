using Anopin.TelegramBot.Database.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Anopin.TelegramBot.Web.Areas.Admin.Users;

[Authorize(Policy = Roles.AdminPolicy)]
public class Index : PageModel
{
    public void OnGet()
    {
    }
}