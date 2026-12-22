using BlazorApp1.Models;
using BlazorApp1.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace BlazorApp1.Components.Shared;
public partial class SubscriptionCard
{
    [Inject] private ILogger<SubscriptionCard> Logger { get; set; }
    [Inject] private IJSRuntime JSRuntime { get; set; }
    [Inject] private IProductsMS ProductService { get; set; }
    [Inject] private ICartService CartService { get; set; }

    [Parameter] public ItemDTO CartItem { get; set; }
    [Parameter] public bool CanRemove { get; set; }
    [Parameter] public bool IsProcessing { get; set; }

    private SubscriptionDTO Subscription { get; set; }

    protected override async Task OnInitializedAsync()
    {
        var subs = await ProductService.GetSubscriptions();
        Subscription = subs.Subs.FirstOrDefault(s => s.Id == CartItem.ProductId);
    }

    public async Task Remove()
    {
        await CartService.RemoveItem(CartItem.Id);
    }

    protected async Task CloseCart()
    {
        await JSRuntime.InvokeVoidAsync("CheckoutJs.Close");
    }
}

