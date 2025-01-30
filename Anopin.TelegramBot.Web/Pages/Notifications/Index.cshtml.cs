using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Anopin.TelegramBot.Web.PageModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Anopin.TelegramBot.Web.Pages.Notifications;

public class IndexModel(
    IUserRepository userRepository,
    INotificationRepository notificationRepository,
    ILogger<PageModel> logger)
    : PaginatedPageModel<Notification>
{
    public IEnumerable<Notification> Items { get; set; } = Enumerable.Empty<Notification>();

    public async Task<IActionResult> OnGetAsync()
    {
        var notifications = await notificationRepository.GetAsync();
        Items = GetPaginatedItems(notifications.AsQueryable(), PageNumber);

        return Page();
    }

    public async Task<IActionResult> OnPostRunAsync(long? id)
    {
        if (!id.HasValue)
            return RedirectToAction("Get");
        
        var notification = await notificationRepository.GetAsync(id.Value);
        if (notification == null)
            return NotFound();
        
        
        return Page();
    }

    public async Task<IActionResult> OnPostPauseAsync(long? id)
    {
        return Page();
    }

    public async Task<IActionResult> OnPostDeleteAsync(long? id)
    {
        if (id != null)
            await notificationRepository.DeleteAsync(id.Value);

        return await OnGetAsync();
    }


    public readonly Dictionary<JobStatus, string> StatusIconClasses = new()
    {
        [JobStatus.Created] = "bi bi-record-circle text-secondary",
        [JobStatus.Running] = "bi bi-play-circle text-info",
        [JobStatus.Queued] = "bi bi-record-circle text-primary",
        [JobStatus.Paused] = "bi bi-pause-circle text-warning",
        [JobStatus.Completed] = "bi bi-check-circle text-success",
        [JobStatus.Exception] = "bi bi-exclamation-circle text-danger",
    };
}