using BlazorApp1.Models;
using System.Text.Json;
using System.Net.Http.Json;

namespace BlazorApp1.Services;

public class CartsMS : ICartsMS
{
    public string ServiceName => typeof(CartsMS).Name;
    private HttpClient Client { get; set; }

    public CartsMS(HttpClient client)
    {
        Client = client;
    }

    public async Task<ShoppingCartDTO> GetShoppingCart(Guid userId)
    {
        try
        {
            var response = await Client.GetAsync($"/ShoppingCarts/{userId}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ShoppingCartDTO>() ?? new ShoppingCartDTO();
        }
        catch (Exception ex)
        {
            // Log exception if necessary
            return new ShoppingCartDTO();
        }
    }

    public async Task<ShoppingCartDTO> AddItemsToCart(Guid id, ItemsDTO items)
    {
        try
        {
            var response = await Client.PostAsync($"/ShoppingCarts/{id}/items", JsonContent.Create(items));
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ShoppingCartDTO>() ?? new ShoppingCartDTO();
        }
        catch (Exception ex)
        {
            // Log exception if necessary
            return new ShoppingCartDTO();
        }
    }

    public async Task<ShoppingCartDTO> RemoveItem(Guid id, Guid itemId)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Delete, $"/ShoppingCarts/{id}/items/{itemId}")
            {
                Content = JsonContent.Create(string.Empty)
            };
            var response = await Client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ShoppingCartDTO>() ?? new ShoppingCartDTO();
        }
        catch (Exception ex)
        {
            // Log exception if necessary
            return new ShoppingCartDTO();
        }
    }

    public async Task<ShoppingCartDTO> UpdateCartItem(Guid id, ItemDTO item)
    {
        try
        {
            var response = await Client.PostAsync($"/ShoppingCarts/{id}/items/{item.Id}", JsonContent.Create(item));
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ShoppingCartDTO>() ?? new ShoppingCartDTO();
        }
        catch (Exception ex)
        {
            // Log exception if necessary
            return new ShoppingCartDTO();
        }
    }

    public async Task<ShoppingCartDTO> ClearItems(Guid id)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Delete, $"/ShoppingCarts/{id}/items")
            {
                Content = JsonContent.Create(string.Empty)
            };
            var response = await Client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ShoppingCartDTO>() ?? new ShoppingCartDTO();
        }
        catch (Exception ex)
        {
            // Log exception if necessary
            return new ShoppingCartDTO();
        }
    }
}
