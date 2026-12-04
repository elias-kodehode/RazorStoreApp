using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorShoppingApp.Data;
using RazorShoppingApp.Models;
using RazorShoppingApp.Results.Users;
using RazorShoppingApp.Services;

namespace RazorShoppingApp.Pages.Dashboard.Users;

public class ManageModel(
    UserManager<ApplicationUser> userManager,
    UserManagementService userManagement) : PageModel
{


    public ApplicationUser AppUser { get; private set; } = default!;
    public IList<string> UserRoles { get; private set; } = [];

    public List<Order> Orders { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(string id)
    {
        var user = await userManager.FindByIdAsync(id);

        if (user is null)
            return NotFound();


        this.Orders = await userManagement.GetOrdersByUserIdAsync(user.Id);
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

        ToggleRoleResult result = await userManagement.ToggleRoleAsync(user.Id);


        return result switch
        {
            ResultCases.UserPromoted => RedirectToPage(new { id })
        };

        return RedirectToPage(new { id });
    }



}
