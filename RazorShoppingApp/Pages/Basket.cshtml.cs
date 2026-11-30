using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorShoppingApp.Models;
using RazorShoppingApp.Results;
using RazorShoppingApp.Services;

namespace RazorShoppingApp.Pages;

public class BasketModel(
    BasketService basketService,
    OrderService orderService) : PageModel
{
    public Basket? Basket { get; set; } = null;

    public async Task<IActionResult> OnGetAsync()
    {
        this.Basket = await basketService.GetBasketAsync();

        return Page();
    }


    public async Task<IActionResult> OnPostPurchaseAsync()
    {
        var result = await orderService.CheckoutAsync();

        return result switch
        {
            CheckoutSuccess => RedirectToPage("/Orders"),
            InsufficientCredit credit => ShowError($"You need {credit.Required - credit.Available:N2} NOK more to complete this purchase."),
            EmptyBasket => ShowError("Basket is empty"),
            BasketNotFound => ShowError("Basket not found")
        };
    }

    public async Task<IActionResult> OnPostUpdateQuantityAsync(int basketItemId, int quantity)
    {
        var result = await basketService.UpdateQuantityAsync(basketItemId, quantity);

        return result switch
        {
            QuantityUpdated => RedirectToPage(),
            InvalidQuantity error => ShowError($"{error.Quantity} is not a valid quantity. Must be atleast 1."),
            BasketItemNotFound => ShowError("This item is no longer in your basket")
        };
    }

    public async Task<IActionResult> OnPostDeleteBasketItemAsync(int id)
    {
        var result = await basketService.DeleteBasketItemAsync(id);

        return result switch
        {
            BasketItemDeleted => RedirectToPage(),
            BasketItemNotFound => ShowError("This item is no longer in your baket")
        };
    }

    public async Task<IActionResult> OnPostPlaceOrder()
    {
        var basket = await basketService.GetBasketAsync();

        if (basket is null)
        {
            return RedirectToPage();
        }



        return RedirectToPage();
    }

    private RedirectToPageResult ShowError(string message)
    {
        TempData["Error"] = message;
        return RedirectToPage();
    }
}
