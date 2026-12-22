using WebApplication1.Models;

namespace WebApplication1.Services;

public interface IShoppingCartService
{
    Task<ShoppingCart> GetShoppingCart(Guid userId);


    Task<ShoppingCart> AddItems(Guid cartId, ItemsDTO cartItems, CancellationToken cancellationToken);
    Task<ShoppingCart> UpdateItem(Guid cartId, Guid itemId, Item updatedItem);
    Task<ShoppingCart> RemoveItem(Guid cartId, Guid itemId);
    Task<ShoppingCart> ClearCart(Guid cartId);

}
