using Anopin.TelegramBot.Bot.Services;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Microsoft.AspNetCore.Mvc;

namespace Anopin.TelegramBot.Web.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class NotificationController(
    IBotNotification bot,
    IUserRepository userRepository) : ControllerBase
{
    [HttpPost("send")]
    public async Task<IActionResult> SendNotification([FromBody] NotificationRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
            return BadRequest("Message is empty.");


        var user = await userRepository.GetAsync(request.UserId);
        if (user == null)
            return BadRequest($"User with id `{request.UserId}` not found.");


        var notification = new Notification
        {
            Name = "Оповещение",
            Content = request.Message,
            Status = JobStatus.Created,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var status = await bot.SendNotification(user, notification);
        return Ok(status);
    }


    public class NotificationRequest
    {
        public long UserId { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}