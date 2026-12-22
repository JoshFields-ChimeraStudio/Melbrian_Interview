using BlazorApp1.Models;
using BlazorApp1.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorApp1.Components.Pages.Services;

public partial class ServerComponent
{
    [Inject] private ILogger<ServerComponent> Logger { get; set; }
    [Inject] private ICartService CartService { get; set; }

    [Parameter] public VirtualMachineDTO Model { get; set; }
    [Parameter] public SubscriptionDTO Subscription { get; set; }
    private uint Quantity { get; set; } = 1;

    protected override async Task OnInitializedAsync()
    {
    }

    public void MinusQuantity()
    {
        Quantity--;
        if (Quantity < 1)
        {
            Quantity = 1;
        }
    }

    public void PlusQuantity()
    {
        Quantity++;
        if (Quantity > 999)
        {
            Quantity = 999;
        }
    }

    public async Task AddToCart()
    {
        try
        {
            Model.Quantity = Quantity;
            await CartService.AddServer(Model.ConvertToCartItem(), Subscription);

            Quantity = 1;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Failed to add server to cart");
        }

    }
}
