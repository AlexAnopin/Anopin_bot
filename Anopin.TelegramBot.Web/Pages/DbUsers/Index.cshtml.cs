using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Anopin.TelegramBot.Web.Pages.DbUsers;

public class IndexModel(IUserRepository userRepository) : PageModel
{
    public IEnumerable<DbUser> Users { get; set; } = default!;

    public async Task OnGetAsync() =>
        Users = await userRepository.GetAsync();
}