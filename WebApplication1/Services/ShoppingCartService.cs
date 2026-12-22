using Microsoft.EntityFrameworkCore;
using System.Reflection;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Services;

public class ShoppingCartService : IShoppingCartService
{
    private readonly QuetzData _cartContext;
    private readonly IProductService _productService;

    public ShoppingCartService(QuetzData context, IProductService productService)
    {
        _cartContext = context;
        _productService = productService;
    }

    public Task<ShoppingCart> GetShoppingCart(Guid userId)
    {
        return _cartContext.ShoppingCarts
            .Include(c => c.Items)
            .Where(c => c.UserId == userId)
            .FirstOrDefaultAsync();
    }

    public async Task<ShoppingCart> AddItems(Guid cartId, ItemsDTO cartItems, CancellationToken cancellationToken)
    {
        var cart = await _cartContext.ShoppingCarts
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.Id == cartId, cancellationToken);

        // Never trust a price or spec sent by the client for a custom server:
        // validate it and re-price it here. Throws CartValidationException if invalid.
        foreach (var item in cartItems.Items.Where(i => i.Type == ProductTypes.CustomVirtualMachine))
        {
            await PriceCustomVm(item, cancellationToken);
        }

        try
        {
            foreach (var item in cartItems.Items)
            {
                var cartItem = cart.Items.FirstOrDefault(i => IsSameLine(i, item));
                if (cartItem == null)
                {
                    cart.Items.Add(item);
                }
                else
                {
                    cartItem.Quantity += item.Quantity;
                }
            }
            await _cartContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            string msg = ex.Message;
        }

        return cart;
    }

    /// <summary>
    /// Two cart items are the same line when they are the same product. Custom servers all
    /// share one ProductId, so they are only the same line when their specs also match.
    /// </summary>
    private static bool IsSameLine(Item existing, Item incoming)
    {
        if (existing.ProductId != incoming.ProductId || existing.Type != incoming.Type)
        {
            return false;
        }

        if (incoming.Type != ProductTypes.CustomVirtualMachine)
        {
            return true;
        }

        return existing.Ram == incoming.Ram
            && existing.Cores == incoming.Cores
            && existing.Storage == incoming.Storage
            && existing.BackupStorage == incoming.BackupStorage;
    }

    private async Task PriceCustomVm(Item item, CancellationToken cancellationToken)
    {
        var quote = await _productService.QuoteCustomVm(new CustomVmConfiguration
        {
            Ram = item.Ram,
            Cores = item.Cores,
            Storage = item.Storage,
            BackupStorage = item.BackupStorage,
        }, cancellationToken);

        if (!quote.IsValid)
        {
            throw new CartValidationException(string.Join(" ", quote.Errors.Values));
        }

        if (item.Quantity < 1)
        {
            throw new CartValidationException("Quantity must be at least 1.");
        }

        item.ProductId = CustomVmCatalog.ProductId;
        item.UnitPrice = quote.UnitPrice;
        item.Discount = 0m;
        item.RelatedProductId = quote.IncludedSubscription?.Id;
        item.Priority = quote.IncludedSubscription?.Priority ?? 0;
    }

    public async Task<ShoppingCart> UpdateItem(Guid cartId, Guid itemId, Item updatedItem)
    {
        var cart = await _cartContext.ShoppingCarts
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.Id == cartId);

        var item = cart.Items.FirstOrDefault(i => i.Id == itemId);
        if (item != null)
        {
            item.Quantity = updatedItem.Quantity;

            await _cartContext.SaveChangesAsync();
        }

        return cart;
    }

    public async Task<ShoppingCart> RemoveItem(Guid cartId, Guid itemId)
    {
        var cart = await _cartContext.ShoppingCarts
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.Id == cartId);

        var cartItem = cart.Items.FirstOrDefault(i => i.Id == itemId);
        if (cartItem != null)
        {
            cart.Items.Remove(cartItem);
            _cartContext.Items.Remove(cartItem);
            await _cartContext.SaveChangesAsync();
        }

        return cart;
    }

    public async Task<ShoppingCart> ClearCart(Guid cartId)
    {
        var cart = await _cartContext.ShoppingCarts
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.Id == cartId);

        foreach (var item in cart.Items)
        {
            _cartContext.Items.Remove(item);
        }
        cart.Items.Clear();
        await _cartContext.SaveChangesAsync();

        return cart;
    }
}
