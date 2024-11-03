using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Anopin.TelegramBot.Web.PageModels;
using Microsoft.AspNetCore.Mvc;

namespace Anopin.TelegramBot.Web.Pages.Notifications;

public class IndexModel(IUserRepository userRepository, INotificationRepository notificationRepository)
    : PaginatedPageModel<Notification>
{
    public IEnumerable<Notification> Items { get; set; } = Enumerable.Empty<Notification>();

    public async Task<IActionResult> OnGetAsync()
    {
        var notifications = await notificationRepository.GetAsync();
        Items = GetPaginatedItems(notifications.AsQueryable(), PageNumber);

        return Page();
    }
}