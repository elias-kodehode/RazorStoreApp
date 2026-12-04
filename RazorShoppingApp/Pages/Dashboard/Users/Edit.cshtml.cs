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

    [BindProperty]
    public AddCreditInput CreditInput { get; set; } = new();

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


    public async Task<IActionResult> OnPostAddCreditAsync(string id)
    {
        if (!ModelState.IsValid)
            return ShowError(id, "Please enter a valid credit amount.");

        AddCreditResult result = await userManagement.AddCreditAsync(id, CreditInput.Amount);


        return result switch
        {
            ResultCases.CreditAdded x => ShowSuccess(id, $"Added {x.Added} credit, new total balance is {x.TotalBalance}."),
            ResultCases.UserNotFound => ShowError(id, "User not found"),
            ResultCases.InvalidCreditAmount x => ShowError(id, "The requested credit amount is zero or negative"),
            ResultCases.IdentityOperationFailed x => ShowError(id, string.Join(" ", x.Errors.Select(error => error.Description)))
        };
    }

    public async Task<IActionResult> OnPostToggleRoleAsync(string id)
    {

        ToggleRoleResult result = await userManagement.ToggleRoleAsync(id);


        return result switch
        {
            ResultCases.UserPromoted => ShowSuccess(id, "User was promoted"),
            ResultCases.UserDemoted => ShowSuccess(id, "User was demoted"),
            ResultCases.UserNotFound => NotFound(),
            ResultCases.CannotModifySelf => ShowError(id, "Cannot modify self"),
            ResultCases.IdentityOperationFailed x => ShowError(id,
                string.Join(" ", x.Errors.Select(error => error.Description)))
        };

    }

    private RedirectToPageResult ShowSuccess(string id, string message)
    {
        TempData["Success"] = message;
        return RedirectToPage(new { id });
    }

    private RedirectToPageResult ShowError(string id, string message)
    {
        TempData["Error"] = message;
        return RedirectToPage(new { id });
    }


}
