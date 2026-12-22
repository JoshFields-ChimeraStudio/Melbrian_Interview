using BlazorApp1.Models;
using BlazorApp1.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Options;

namespace BlazorApp1.Components.Layout;

public partial class NavMenu : IDisposable
{
    [Inject] NavigationManager Navigation { get; set; }
    [Inject] ICartService CartService { get; set; }

    [Inject] ICheckoutService CheckoutService { get; set; }

    ShoppingCartDTO Cart;
    private bool Pluse { get; set; }
    protected Timer UptimeTickTimer { get; set; }

    protected override async Task OnInitializedAsync()
    {
        CartService.OnCartUpdated += ShoppingCartUpdated;
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (Cart == null)
        {
            Cart = CartService.GetCart();
            if (Cart?.Items?.Count > 0)
            {
                StartCartPulse();
            }
            StateHasChanged();
        }
    }

    void IDisposable.Dispose()
    {
        CartService.OnCartUpdated -= ShoppingCartUpdated;
    }

    private void ShoppingCartUpdated()
    {
        Cart = CartService.GetCart();
        StartCartPulse();
        StateHasChanged();
    }

    private void StartCartPulse()
    {
        if (UptimeTickTimer != null)
        {
            UptimeTickTimer.Change(Timeout.Infinite, Timeout.Infinite);
        }
        UptimeTickTimer = new Timer(EndCartPulse, null, 2000, Timeout.Infinite);
        Pluse = true;
    }

    private async void EndCartPulse(object? state)
    {
        Pluse = false;
        UptimeTickTimer.Change(Timeout.Infinite, Timeout.Infinite);
        await InvokeAsync(StateHasChanged);
    }

    private bool _open;

    private void ToggleDrawer()
    {
        _open = !_open;
    }

    private string CartBadgeClass()
    {
        return $"mr-10 {(Pluse ? "add-product" : "")}";
    }

    private Task OpenCheckout()
    {
        return CheckoutService.ShowCheckoutDialog();
    }
}

