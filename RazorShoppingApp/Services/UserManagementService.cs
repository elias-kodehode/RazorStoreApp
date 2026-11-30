using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RazorShoppingApp.Data;
using RazorShoppingApp.Models;
using RazorShoppingApp.Results;

namespace RazorShoppingApp.Services;

public class UserManagementService(
    AppDbContext db,
    ICurrentUser currentUser,
    UserManager<ApplicationUser> userManager)
{
    public Task<List<Order>> GetOrdersByUserIdAsync(string userId)
    {
        return db
            .Orders
            .AsNoTracking()
            .Include(order => order.Items)
            .Where(order => order.UserId == userId).ToListAsync();
    }


    public async Task<ToggleRoleResult> ToggleRoleAsync(string userId)
    {

        if (!currentUser.IsInRole(Roles.Admin))
            throw new UnauthorizedAccessException();

        if (currentUser.UserId == userId)
            return new CannotModifySelf();

        var user = await userManager.FindByIdAsync(userId);

        if (user is null)
            return new UserNotFound();


        var isAdmin = await userManager.IsInRoleAsync(user, Roles.Admin);

        var result = isAdmin ?
            await userManager.RemoveFromRoleAsync(user, Roles.Admin)
            : await userManager.AddToRoleAsync(user, Roles.Admin);

        if (!result.Succeeded)
            return new RoleUpdateFailed(result.Errors);

        if (isAdmin)
            return new UserDemoted();

        return new UserPromoted();
    }
}
