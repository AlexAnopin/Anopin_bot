using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Microsoft.AspNetCore.Mvc;

namespace Anopin.TelegramBot.Web.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class UserController(IUserRepository userRepository) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var users = await userRepository.GetAsync();
        return Ok(users);
    }


    [HttpGet("search")]
    public async Task<IActionResult> Search(string query)
    {
        if (query.Length <= 2)
            return Ok(Array.Empty<DbUser>());

        var users = await userRepository.GetAsync();
        var filteredUsers = users
            .Where(u => u.Username?.Contains(query) ?? false)
            .ToList();

        return Ok(filteredUsers);
    }
}