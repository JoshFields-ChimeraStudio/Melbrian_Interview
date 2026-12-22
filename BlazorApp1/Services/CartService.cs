using BlazorApp1.Models;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.AspNetCore.Cors.Infrastructure;

namespace BlazorApp1.Services;

public class CartService : ICartService
{
    private readonly ILogger<CartService> _logger;
    private ShoppingCartDTO _shoppingCart;
    private readonly ICartsMS _client;
    private readonly ProtectedSessionStorage _protectedSessionStore;
    private readonly IProductsMS _productService;

    public event Action OnCartUpdated;
    public event Action<Guid, Guid> OnSubscriptionSwapped;

    public CartService(ILogger<CartService> logger, ICartsMS client, ProtectedSessionStorage protectedSessionStore, IProductsMS productService)
    {
        _logger = logger;
        _client = client;
        _protectedSessionStore = protectedSessionStore;
        _productService = productService;
        _shoppingCart = new ShoppingCartDTO();
    }

    public ShoppingCartDTO GetCart()
    {
        return _shoppingCart;
    }

    public async Task Initialize()
    {
        //Grab the cart id from local storage
        _shoppingCart = await _client.GetShoppingCart(Guid.Parse("fa9d9665-564e-4561-aa00-70f7523d6df8"));

        OnCartUpdated?.Invoke();
    }

    public async Task AddItem(ItemDTO item)
    {
        // A cart holds exactly one subscription: adding one replaces any already in the cart.
        if (item.Type == ProductTypes.Subscription)
        {
            var existingSub = GetSubscription();
            if (existingSub != null)
            {
                // Capture the ProductId before removing — the item will be gone
                // from the cart by the time we need to display its name.
                var previousProductId = existingSub.ProductId;
                _shoppingCart = await _client.RemoveItem(_shoppingCart.Id, existingSub.Id);

                // Notify page-level components that a swap occurred so they can
                // display a confirmation snackbar to the user.
                // Passes: (old subscription ProductId, new subscription ProductId)
                OnSubscriptionSwapped?.Invoke(previousProductId, item.ProductId);
            }
        }

        var updatedCart = await _client.AddItemsToCart(_shoppingCart.Id, new ItemsDTO
        {
            Items = new List<ItemDTO>() { item }
        });

        // CartsMS returns an empty cart when the API rejects the item (for example an
        // invalid custom server). Keep the cart we had instead of losing its Id.
        if (updatedCart.Id == Guid.Empty)
        {
            throw new InvalidOperationException("The cart service rejected the item.");
        }

        _shoppingCart = updatedCart;
        OnCartUpdated?.Invoke();
    }

    public async Task AddServer(ItemDTO server, SubscriptionDTO includedSubscription)
    {
        await AddItem(server);

        // Keep the subscription already in the cart if it is a higher tier than the one this
        // server includes, or the same tier and already free. Otherwise swap to the included one.
        var existing = GetSubscription();
        var existingIsFree = existing != null && existing.Discount >= existing.UnitPrice;
        if (existing != null
            && (existing.Priority > includedSubscription.Priority
                || (existing.Priority == includedSubscription.Priority && existingIsFree)))
        {
            return;
        }

        var subItem = includedSubscription.ConvertToCartItem();
        subItem.Discount = subItem.UnitPrice;
        subItem.RelatedProductId = server.ProductId;
        await AddItem(subItem);
    }

    public async Task RemoveServer(ItemDTO server)
    {
        _shoppingCart = await _client.RemoveItem(_shoppingCart.Id, server.Id);

        // A free (included) subscription only exists because of the servers in the cart.
        // Re-pick it from the servers that are left; a paid subscription is left alone.
        var subscription = GetSubscription();
        if (subscription != null && subscription.Discount >= subscription.UnitPrice)
        {
            _shoppingCart = await _client.RemoveItem(_shoppingCart.Id, subscription.Id);

            var remainingSubIds = GetServers()
                .Where(s => s.RelatedProductId.HasValue)
                .Select(s => s.RelatedProductId!.Value)
                .ToHashSet();

            if (remainingSubIds.Count > 0)
            {
                var subs = await _productService.GetSubscriptions();
                var best = subs.Subs?
                    .Where(s => remainingSubIds.Contains(s.Id))
                    .OrderByDescending(s => s.Priority)
                    .FirstOrDefault();

                if (best != null)
                {
                    var subItem = best.ConvertToCartItem();
                    subItem.Discount = subItem.UnitPrice;
                    await AddItem(subItem);
                    return;
                }
            }
        }

        OnCartUpdated?.Invoke();
    }

    public async Task RemoveItem(Guid itemId)
    {
        _shoppingCart = await _client.RemoveItem(_shoppingCart.Id, itemId);
        OnCartUpdated?.Invoke();
    }

    public async Task UpdateItem(ItemDTO item)
    {
        _shoppingCart = await _client.UpdateCartItem(_shoppingCart.Id, item);
        OnCartUpdated?.Invoke();
    }

    public async Task ClearCart()
    {
        _shoppingCart = await _client.ClearItems(_shoppingCart.Id);
        OnCartUpdated?.Invoke();
    }

    public ItemDTO GetSubscription()
    {
        return _shoppingCart.Items.FirstOrDefault(i => i.Type == ProductTypes.Subscription);
    }

    public List<ItemDTO> GetServers()
    {
        return _shoppingCart?.Items.Where(i => i.Type != ProductTypes.Subscription).ToList();
    }
}
