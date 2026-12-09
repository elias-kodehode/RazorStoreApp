using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorShoppingApp.Models;
using RazorShoppingApp.Services;

namespace RazorShoppingApp.Pages;

public class BasketModel(
    BasketService basketService,
    OrderService orderService,
    ICurrentUser currentUser) : PageModel
{
    public Basket? Basket { get; set; } = null;
    public decimal AvailableCredit { get; private set; }
    public decimal Total => Basket?.CalculateTotal() ?? 0m;
    public decimal RemainingCredit => AvailableCredit - Total;

    public bool CanPurchase => Basket?.Items.Count > 0 && AvailableCredit >= Total;

    public async Task<IActionResult> OnGetAsync()
    {
        var user = await currentUser.GetUserAsync();

        if (user is null)
            return Challenge();

        this.AvailableCredit = user.Credit;

        this.Basket = await basketService.GetBasketAsync();

        return Page();
    }


    public async Task<IActionResult> OnPostPurchaseAsync()
    {
        var result = await orderService.CheckoutAsync();


        return result switch
        {
            ResultCases.CheckoutSuccess => RedirectToPage("/Orders"),
            ResultCases.InsufficientCredit credit => ShowError($"You need {credit.Required - credit.Available:N2} NOK more to complete this purchase."),
            ResultCases.EmptyBasket => ShowError("Basket is empty"),
            ResultCases.BasketNotFound => ShowError("Basket not found")
        };
    }

    public async Task<IActionResult> OnPostUpdateQuantityAsync(int basketItemId, int quantity)
    {
        var result = await basketService.UpdateQuantityAsync(basketItemId, quantity);

        return result switch
        {
            ResultCases.QuantityUpdated => RedirectToPage(),
            ResultCases.InvalidQuantity error => ShowError($"{error.Quantity} is not a valid quantity. Must be atleast 1."),
            ResultCases.BasketItemNotFound => ShowError("This item is no longer in your basket")
        };
    }

    public async Task<IActionResult> OnPostDeleteBasketItemAsync(int id)
    {
        var result = await basketService.DeleteBasketItemAsync(id);

        return result switch
        {
            ResultCases.BasketItemDeleted => RedirectToPage(),
            ResultCases.BasketItemNotFound => ShowError("This item is no longer in your baket")
        };
    }

    public async Task<IActionResult> OnGetPreviewAsync()
    {
        var basket = await basketService.GetBasketAsync();

        return Partial("_BasketPreview", basket);
    }

    private RedirectToPageResult ShowError(string message)
    {
        TempData["Error"] = message;
        return RedirectToPage();
    }
}
