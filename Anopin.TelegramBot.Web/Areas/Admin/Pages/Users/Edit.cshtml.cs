using System.ComponentModel.DataAnnotations;
using Anopin.TelegramBot.Database.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Anopin.TelegramBot.Web.Areas.Admin.Pages.Users;

[Authorize(Policy = Roles.AdminPolicy)]
public class EditModel(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager) : PageModel
{
    [BindProperty] public InputModel Input { get; set; } = new();
    public List<string> AvailableRoles { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(string? id)
    {
        await UpdateRolesAsync();

        if (id == null)
            return Page();

        var currentId = userManager.GetUserId(User)!;
        if (currentId == id)
            return Forbid();

        var user = await userManager.FindByIdAsync(id);
        if (user == null)
            return NotFound();

        Input = new InputModel
        {
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email,
            Roles = (await userManager.GetRolesAsync(user)).ToList()
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await UpdateRolesAsync();
            return Page();
        }

        IdentityUser? user;
        if (Input.Id == null)
        {
            user = new IdentityUser
            {
                UserName = Input.UserName,
                Email = Input.Email,
                EmailConfirmed = true,
            };
            var result = await userManager.CreateAsync(user, Input.Password ?? "");
            if (!result.Succeeded)
                return BadRequest(result.Errors);
        }
        else
        {
            user = await userManager.FindByIdAsync(Input.Id);
            if (user == null)
                return NotFound();

            user.UserName = Input.UserName;
            user.Email = Input.Email;
            user.EmailConfirmed = true;

            if (!string.IsNullOrEmpty(Input.Password))
                user.PasswordHash = userManager.PasswordHasher.HashPassword(user, Input.Password);

            var result = await userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return BadRequest(result.Errors);
        }

        var userRoles = await userManager.GetRolesAsync(user);
        await userManager.RemoveFromRolesAsync(user, userRoles);
        await userManager.AddToRolesAsync(user, Input.Roles);

        return RedirectToPage("/Index");
    }

    public IActionResult OnPostGeneratePassword()
    {
        Input.Password = Guid.NewGuid().ToString("N").Substring(0, 12);
        UpdateRoles();
        return Page();
    }

    private async Task UpdateRolesAsync()
    {
        AvailableRoles = await roleManager.Roles
            .Select(x => x.Name ?? string.Empty)
            .Where(x => !string.IsNullOrEmpty(x)).ToListAsync();
    }

    private void UpdateRoles()
    {
        AvailableRoles = roleManager.Roles
            .Select(x => x.Name ?? string.Empty)
            .Where(x => !string.IsNullOrEmpty(x)).ToList();
    }

    public class InputModel
    {
        public string? Id { get; set; }

        [Required] public string? UserName { get; set; }

        [Required] [EmailAddress] public string? Email { get; set; }

        public string? Password { get; set; }

        public List<string> Roles { get; set; } = new();
    }
}