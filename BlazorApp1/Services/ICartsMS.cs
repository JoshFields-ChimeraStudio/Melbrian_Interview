using BlazorApp1.Models;

namespace BlazorApp1.Services;

public interface ICartsMS
{
    Task<ShoppingCartDTO> GetShoppingCart(Guid userId);
    Task<ShoppingCartDTO> AddItemsToCart(Guid userId, ItemsDTO items);
    Task<ShoppingCartDTO> RemoveItem(Guid userId, Guid itemId);
    Task<ShoppingCartDTO> UpdateCartItem(Guid userId, ItemDTO item);
    Task<ShoppingCartDTO> ClearItems(Guid id);
}