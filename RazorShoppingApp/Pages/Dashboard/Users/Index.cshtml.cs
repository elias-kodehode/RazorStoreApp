using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorShoppingApp.Data;

namespace RazorShoppingApp.Pages.Dashboard.Users;

public class IndexModel(
    AppDbContext db) : PageModel
{
    public List<UserView> Users { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync()
    {

        this.Users = await db
            .Users
            .AsNoTracking()
            .OrderBy(user => user.UserName)
            .Select(user => new UserView(
                user,
                db.UserRoles
                .Where(userRole => userRole.UserId == user.Id)
                .Join(
                    db.Roles, userRole => userRole.RoleId,
                    role => role.Id,
                    (userRole, role) => role.Name!)
                .ToList()
                ))
                .ToListAsync();
        return Page();
    }
}


public sealed record UserView(
    ApplicationUser User,
    IList<string> Roles);