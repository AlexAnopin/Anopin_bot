using Anopin.TelegramBot.Database.Interfaces;
using Anopin.TelegramBot.Database.Models;
using Anopin.TelegramBot.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Anopin.TelegramBot.Web.Pages.Notifications;

public class CreateModel(
    INotificationRepository notificationRepository,
    IUserRepository userRepository,
    ICustomElementRepository customElementRepository,
    ILogger<PageModel> logger) : PageModel
{
    [BindProperty] public NotificationRequest Input { get; set; } = new();
    public IEnumerable<CustomElement> CustomElements { get; set; } = Enumerable.Empty<CustomElement>();

    public async Task<IActionResult> OnGetAsync(long? id)
    {
        var customs = await customElementRepository.GetAsync();
        CustomElements = customs.ToList();

        Notification? copiedNotification = null;
        if (id != null)
            copiedNotification = await notificationRepository.GetAsync(id.Value);


        if (copiedNotification != null)
        {
            Input.NotificationName = copiedNotification.Name + "(Копия)";
            Input.NotificationText = copiedNotification.Content;
            Input.CustomElements = copiedNotification.Elements.Select(GetCustomElement).ToList();
            Input.Users = copiedNotification.Users.Select(x => GetPreinstalledUser(x.UserId)).ToList();
        }
        
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var elements = Input.CustomElements.Where(x => !x.Removed).ToList();
        Input.CustomElements = elements;

        if (!ModelState.IsValid)
        {
            logger.LogInformation("state is not valid");
            return Page();
        }

        return Redirect("./Index");
        var notification = await CreateNotificationAsync();
        if (notification)
            return RedirectToPage("./Index");

        return BadRequest("Can't create notification");
    }


    private async Task<bool> CreateNotificationAsync()
    {
        var notification = new Notification()
        {
            Content = Input.NotificationText ?? string.Empty,
            Name = Input.NotificationName ?? string.Empty,
        };

        notification.Elements = new List<NotificationCustomElement>();
        notification.Users = new List<UserNotification>();

        foreach (var customElement in Input.CustomElements)
        {
            var element = new NotificationCustomElement()
            {
                CustomElementId = customElement.CustomElementId,
                Value = customElement.ValueText + " " + customElement.KeyText
            };

            notification.Elements.Add(element);
        }

        foreach (var userForm in Input.Users.Where(x => x.IsChecked))
        {
            var user = new UserNotification()
            {
                UserId = userForm.UserId,
            };

            notification.Users.Add(user);
        }

        var result = await notificationRepository.CreateNotification(notification);
        logger.LogDebug("Result of creation is {result}", result);
        return result != null;
    }

    private CustomElementForm GetCustomElement(NotificationCustomElement customElement)
    {
        var form = new CustomElementForm()
        {
            CustomElementId = customElement.Id,
            ValueDescription = customElement.CustomElement.ValueDescription
        };

        var space = customElement.Value.IndexOf(' ', StringComparison.Ordinal);
        if (space < 0)
        {
            form.ValueText = customElement.Value;
        }
        else
        {
            form.KeyText = customElement.Value[..space];
            form.ValueText = customElement.Value[(space + 1)..];
        }

        return form;
    }

    private static UserForm GetPreinstalledUser(long userId)
    {
        var user = UserForm.FromId(userId);
        user.IsChecked = true;
        return user;
    }
}