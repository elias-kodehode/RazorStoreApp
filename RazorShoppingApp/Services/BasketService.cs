using Microsoft.EntityFrameworkCore;
using RazorShoppingApp.Data.Repositories;
using RazorShoppingApp.Models;
using RazorShoppingApp.Results.Basket;

namespace RazorShoppingApp.Services;

public class BasketService(
    AppDbContext db,
    BasketRepository basketRepository,
    ICurrentUser currentUser)
{
    private static readonly TimeSpan BasketLifetime = TimeSpan.FromDays(5);
    private string UserId => currentUser.UserId ?? throw new UnauthorizedAccessException("User must be authenticated.");


    private async Task<Basket> GetOrCreateBasketAsync()
    {
        var basket = await db
            .Baskets
            .Include(basket => basket.Items)
            .FirstOrDefaultAsync(x => x.UserId == UserId);

        var now = DateTime.UtcNow;

        //return early if a basket exists and it has not expired
        if (basket is not null && basket.ExpiresAt > now)
            return basket;

        if (basket is null)
        {
            basket = new Basket
            {
                UserId = UserId,
            };
            db.Baskets.Add(basket);
        }

        basket.ExpiresAt = now.Add(BasketLifetime);
        basket.Items.Clear();
        basket.CreatedAt = now;
        await db.SaveChangesAsync();
        return basket;
    }

    public Task<int> GetTotalQuantityAsync()
        => basketRepository.GetTotalQuantityAsync(UserId);

    public Task<Basket?> GetBasketAsync()
    {
        return db
            .Baskets
            .Include(basket => basket.Items)
            .ThenInclude(item => item.Product)
            .FirstOrDefaultAsync(basket => basket.UserId == UserId && basket.ExpiresAt > DateTime.UtcNow);
    }

    public async Task<AddProductResult> AddProductAsync(int productId, int quantity = 1)
    {
        if (quantity <= 0)
            return new ResultCases.InvalidQuantity(quantity);

        var exists = await db.Products.AnyAsync(x => x.Id == productId);

        if (!exists)
            return new ResultCases.ProductNotFound();

        var basket = await GetOrCreateBasketAsync();



        var basketItem = await db.BasketItems.FirstOrDefaultAsync(x => x.BasketId == basket.Id && x.ProductId == productId);

        if (basketItem is not null)
            basketItem.Quantity += quantity;
        else
        {
            basketItem = new BasketItem
            {
                BasketId = basket.Id,
                ProductId = productId,
                Quantity = quantity
            };

            db.BasketItems.Add(basketItem);
        }

        RefreshExpiration(basket);
        await db.SaveChangesAsync();

        return new ResultCases.ProductAdded();
    }

    public async Task<UpdateQuantityResult> UpdateQuantityAsync(int basketItemId, int quantity)
    {
        if (quantity <= 0)
            return new ResultCases.InvalidQuantity(quantity);


        var basketItem = await GetBasketItemAsync(basketItemId);

        if (basketItem is null)
            return new ResultCases.BasketItemNotFound();


        basketItem.Quantity = quantity;


        RefreshExpiration(basketItem.Basket);

        await db.SaveChangesAsync();
        return new ResultCases.QuantityUpdated();
    }

    private static void RefreshExpiration(Basket basket)
    {
        basket.ExpiresAt = DateTime.UtcNow.Add(BasketLifetime);
    }

    private Task<BasketItem?> GetBasketItemAsync(int basketItemId)
    {
        return db
            .BasketItems
            .Include(item => item.Basket)
            .FirstOrDefaultAsync(item =>
                item.Id == basketItemId &&
                item.Basket.UserId == UserId &&
                item.Basket.ExpiresAt > DateTime.UtcNow);
    }

    public async Task<DeleteBasketItemResult> DeleteBasketItemAsync(int basketItemId)
    {
        var basketItem = await GetBasketItemAsync(basketItemId);

        if (basketItem is null)
            return new ResultCases.BasketItemNotFound();

        db.BasketItems.Remove(basketItem);
        await db.SaveChangesAsync();

        return new ResultCases.BasketItemDeleted();
    }

}
