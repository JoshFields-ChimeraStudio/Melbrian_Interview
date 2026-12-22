using BlazorApp1.Models;
using BlazorApp1.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorApp1.Components.Pages.Dialogs;

public partial class CheckoutDialog : IDisposable
{
    [Inject] private ILogger<CheckoutDialog> Logger { get; set; }
    [Inject] private ICartService CartService { get; set; }

    private ShoppingCartDTO shoppingCart = null;
    private bool ShowReceipt { get; set; }
    private bool AddPayment { get; set; }
    private bool AllowCancel { get; set; }
    private bool cartLoading = true;
    private bool IsProcessing { get; set; }
    private string InvoiceId { get; set; }

    protected override async Task OnInitializedAsync()
    {
        cartLoading = true;
        CartService.OnCartUpdated += ShoppingCartUpdated;
    }

    public void Dispose()
    {
        CartService.OnCartUpdated -= ShoppingCartUpdated;
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            shoppingCart = CartService.GetCart();
            cartLoading = false;
            StateHasChanged();
        }
    }

    private void ShoppingCartUpdated()
    {
        shoppingCart = CartService.GetCart();
        StateHasChanged();
    }
}
