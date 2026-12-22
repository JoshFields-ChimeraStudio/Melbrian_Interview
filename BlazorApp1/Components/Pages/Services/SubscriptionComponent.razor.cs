using BlazorApp1.Models;
using BlazorApp1.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;

namespace BlazorApp1.Components.Pages.Services;

public partial class SubscriptionComponent : IDisposable
{
    [Inject] private ILogger<SubscriptionComponent> Logger { get; set; }
    [Inject] private IProductsMS ProductService { get; set; }
    [Inject] private ICartService CartService { get; set; }

    [Parameter] public SubscriptionDTO Subscription { get; set; }

    SubscriptionsDTO SubsDTO = null;
    SubscriptionDTO SubInCart = null;
    SubscriptionDTO SubOnAccount = null;
    SubscriptionDTO SubByServer = null;

    protected string IsSelected => (OnAccount() || IsInCart() || !IsEnabled()) ? "box--selected" : "";
    protected string IsUpgrade => (Subscription.Discount > 0M) ? "box--upgrade" : "";

    protected override async Task OnInitializedAsync()
    {
        SubsDTO = await ProductService.GetSubscriptions();
        CartService.OnCartUpdated += ShoppingCartUpdated;
    }

    void IDisposable.Dispose()
    {
        CartService.OnCartUpdated -= ShoppingCartUpdated;
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            SetUpSubscription();
            StateHasChanged();
        }
    }

    private void ShoppingCartUpdated()
    {
        SetUpSubscription();
        StateHasChanged();
    }

    public async Task AddToCart()
    {
        if (!IsEnabled())
        {
            return;
        }

        try
        {
            await CartService.AddItem(Subscription.ConvertToCartItem());
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error adding subscription to cart.");
        }
    }

    public async Task RemoveFromCart()
    {
        try
        {
            var subInCart = CartService.GetSubscription();

            if (SubByServer != null && subInCart.ProductId == SubByServer.Id)
            {
                return;
            }

            await CartService.RemoveItem(subInCart.Id);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error removing subscription from cart.");
        }
    }

    public void SetUpSubscription()
    {
        var subInCart = CartService.GetSubscription();
        if (subInCart != null)
        {
            SubInCart = SubsDTO.Subs.FirstOrDefault(s => s.Id == subInCart.ProductId);
        }

        Subscription.Discount = 0M;
        var serversInCart = CartService.GetServers();
        if (serversInCart?.Count > 0)
        {
            var highestServer = serversInCart.OrderByDescending(i => i.Priority)
                .FirstOrDefault();

            SubByServer = SubsDTO.Subs.FirstOrDefault(s => s.Id == highestServer.RelatedProductId);
        }

        if (SubByServer != null && Subscription.Priority > SubByServer.Priority)
        {
            Subscription.Discount = SubByServer.PricePerUnit;
        }
    }

    private bool IsEnabled()
    {
        var enabled = Subscription.Priority >= (SubByServer?.Priority ?? 0)
            && Subscription.Priority > (SubOnAccount?.Priority ?? 0);

        return enabled;
    }

    private bool IsInCart()
    {
        return SubInCart?.Id == Subscription.Id;
    }

    private bool OnAccount()
    {
        return SubOnAccount?.Id == Subscription.Id;
    }
}
