using Microsoft.AspNetCore.Identity;

namespace Anopin.TelegramBot.Web.Areas.Admin.Pages.Users.Models;

public class UserWithRoles
{
    public string Id { get; private init; } = default!;
    public string? UserName { get; private init; }
    public string? Email { get; private init; }
    public string? Roles { get; private init; }
    
    public bool IsSelf { get; set; }

    public static UserWithRoles FromIdentityUser(IdentityUser user, IEnumerable<string> roles)
    {
        return new UserWithRoles()
        {
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email,
            Roles = string.Join(", ", roles),
        };
    }
}