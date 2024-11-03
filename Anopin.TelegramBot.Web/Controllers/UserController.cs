using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Microsoft.AspNetCore.Mvc;

namespace Anopin.TelegramBot.Web.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class UserController(IUserRepository userRepository) : ControllerBase
{
    [HttpGet("search")]
    public async Task<IActionResult> Search(string query, bool? admin = false)
    {
        if (query.Length <= 2)
            return Ok(Array.Empty<DbUser>());

        var users = await userRepository.GetAsync();
        var filteredUsers = users
            .Where(u => admin == null || u.IsAdmin)
            .Where(u => u.Username?.Contains(query) ?? false)
            .Select(u => new {u.Id, u.Username})
            .ToList();

        return Ok(filteredUsers);
    }
}