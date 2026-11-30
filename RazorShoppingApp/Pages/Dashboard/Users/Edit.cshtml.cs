using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorShoppingApp.Data;

namespace RazorShoppingApp.Pages.Dashboard.Users;

public class ManageModel(
    UserManager<ApplicationUser> userManager) : PageModel
{


    public ApplicationUser AppUser { get; private set; } = default!;
    public IList<string> UserRoles { get; private set; } = [];


    public async Task<IActionResult> OnGetAsync(string id)
    {
        var user = await userManager.FindByIdAsync(id);

        if (user is null)
            return NotFound();

        this.AppUser = user;
        this.UserRoles = [.. await userManager.GetRolesAsync(AppUser)];

        return Page();
    }


    public async Task<IActionResult> OnPostMakeMillionareAsync(string id)
    {
        var user = await userManager.FindByIdAsync(id);

        if (user is null) return NotFound();

        user.Credit += 1_000_000m;
        await userManager.UpdateAsync(user);
        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostToggleRoleAsync(string id)
    {
        var user = await userManager.FindByIdAsync(id);

        if (user is null) return NotFound();

        var isAdmin = await userManager.IsInRoleAsync(user, Roles.Admin);

        var result = isAdmin ?
            await userManager.RemoveFromRoleAsync(user, Roles.Admin)
            : await userManager.AddToRoleAsync(user, Roles.Admin);


        if (!result.Succeeded)
        {
            return this.BadRequest(result.Errors.ToList());
        }

        return RedirectToPage(new { id });
    }



}
