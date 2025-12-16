using Anopin.TelegramBot.Bot.Services;
using Anopin.TelegramBot.Bot.Services.Interfaces;
using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Anopin.TelegramBot.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Anopin.TelegramBot.Web.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class NotificationController(
    IBotNotification bot,
    IUserRepository userRepository) : ControllerBase
{
    // [HttpPost("send/test/{id}")]
    // public async Task<IActionResult> SendTextNotification(long id, [FromForm] NotificationRequest Input)
    // {
    //     var user = await userRepository.GetAsync(id);
    //     if (user == null)
    //         return NotFound("user not found");
    //
    //     var content = $"<b> Это тестовое уведомление `{Input.NotificationName}`</b>\n{Input.NotificationText}";
    //     var notification = new Notification()
    //     {
    //         Id = 0,
    //         // TODO Content = content,
    //         CreatedAt = DateTime.UtcNow,
    //         Name = Input.NotificationName ?? Guid.NewGuid().ToString(),
    //     };
    //
    //     notification.Users = new List<UserNotification>()
    //     {
    //         new UserNotification()
    //         {
    //             Id = 0,
    //             Notification = notification,
    //             NotificationId = 0,
    //             UserId = user.Id,
    //             User = user,
    //             Status = JobStatus.Created,
    //         }
    //     };
    //
    //     notification.Elements = new List<NotificationElement>(Input.CustomElements.Count);
    //     foreach (var customElement in Input.CustomElements)
    //     {
    //         var entry = await customElementRepository.GetAsync(customElement.CustomElementId);
    //         if (entry == null)
    //             return NotFound($"Element with id `{customElement.CustomElementId}` not found");
    //
    //         var element = new NotificationElement()
    //         {
    //             Id = 0,
    //             CustomElementId = customElement.CustomElementId,
    //             Notification = notification,
    //             NotificationId = 0,
    //             CustomElement = entry,
    //             Value = customElement.ValueText + " " + customElement.KeyText
    //         };
    //
    //         notification.Elements.Add(element);
    //     }
    //
    //     var result = await bot.SendNotification(user, notification);
    //     return Ok(result);
    // }
    //
    //
    // [HttpGet("custom")]
    // public async Task<IActionResult> GetCustomElements()
    // {
    //     var elements = await customElementRepository.GetAsync();
    //     return Ok(elements);
    // }
    //
    // [HttpGet("custom/{id}")]
    // public async Task<IActionResult> GetCustomElement(long id)
    // {
    //     var element = await customElementRepository.GetAsync(id);
    //     if (element == null)
    //         return NotFound();
    //
    //     return Ok(element);
    // }
}