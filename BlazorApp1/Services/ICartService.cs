using BlazorApp1.Models;

namespace BlazorApp1.Services;

public interface ICartService
{
    event Action OnCartUpdated;

    /// <summary>
    /// Fired when an existing subscription is replaced by a new one.
    /// First Guid is the ProductId of the subscription that was removed.
    /// Second Guid is the ProductId of the subscription being added.
    /// </summary>
    event Action<Guid, Guid> OnSubscriptionSwapped;

    Task Initialize();
    ShoppingCartDTO GetCart();

    Task AddItem(ItemDTO item);

    /// <summary>
    /// Adds a server (pre-built or custom) and the subscription it includes for free.
    /// A higher-tier subscription already in the cart is kept.
    /// </summary>
    Task AddServer(ItemDTO server, SubscriptionDTO includedSubscription);

    /// <summary>
    /// Removes a server line and re-picks the included subscription from the servers left.
    /// </summary>
    Task RemoveServer(ItemDTO server);

    Task RemoveItem(Guid itemId);
    Task UpdateItem(ItemDTO item);
    Task ClearCart();

    ItemDTO GetSubscription();
    List<ItemDTO> GetServers();
}
