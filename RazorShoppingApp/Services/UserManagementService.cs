using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RazorShoppingApp.Data;
using RazorShoppingApp.Models;
using RazorShoppingApp.Results.Users;

namespace RazorShoppingApp.Services;

public class UserManagementService(
    AppDbContext db,
    ICurrentUser currentUser,
    UserManager<ApplicationUser> userManager)
{
    public Task<List<Order>> GetOrdersByUserIdAsync(string userId)
    {
        EnsureAdmin();
        return db
            .Orders
            .AsNoTracking()
            .Include(order => order.Items)
            .Where(order => order.UserId == userId).ToListAsync();
    }



    public async Task<AddCreditResult> AddCreditAsync(string userId, decimal amount)
    {
        EnsureAdmin();

        if (amount <= 0)
            return new ResultCases.InvalidCreditAmount(amount);

        var user = await userManager.FindByIdAsync(userId);

        if (user is null)
            return new ResultCases.UserNotFound();


        user.Credit += amount;
        var result = await userManager.UpdateAsync(user);

        if (!result.Succeeded)
            return new ResultCases.IdentityOperationFailed(result.Errors);

        return new ResultCases.CreditAdded(amount, user.Credit);
    }

    public async Task<ToggleRoleResult> ToggleRoleAsync(string userId)
    {
        EnsureAdmin();

        if (currentUser.UserId == userId)
            return new ResultCases.CannotModifySelf();

        var user = await userManager.FindByIdAsync(userId);

        if (user is null)
            return new ResultCases.UserNotFound();


        var isAdmin = await userManager.IsInRoleAsync(user, Roles.Admin);

        var result = isAdmin ?
            await userManager.RemoveFromRoleAsync(user, Roles.Admin)
            : await userManager.AddToRoleAsync(user, Roles.Admin);

        if (!result.Succeeded)
            return new ResultCases.IdentityOperationFailed(result.Errors);

        if (isAdmin)
            return new ResultCases.UserDemoted();

        return new ResultCases.UserPromoted();
    }

    void EnsureAdmin()
    {
        if (!currentUser.IsInRole(Roles.Admin))
            throw new UnauthorizedAccessException();
    }
}
