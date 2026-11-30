using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorShoppingApp.Data;

namespace RazorShoppingApp.Pages.Dashboard.Users;

public class IndexModel(UserManager<ApplicationUser> userManager) : PageModel
{
    public List<ApplicationUser> Users { get; private set; } = [];


    public async Task<IActionResult> OnGetAsync()
    {
        var users = await userManager.Users.ToListAsync();
        this.Users = users;

        return Page();
    }
}
