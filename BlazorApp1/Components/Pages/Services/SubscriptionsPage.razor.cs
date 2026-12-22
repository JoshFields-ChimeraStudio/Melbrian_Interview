using BlazorApp1.Models;
using BlazorApp1.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using MudBlazor;

namespace BlazorApp1.Components.Pages.Services;

public partial class SubscriptionsPage : IDisposable
{
    [Inject] private ILogger<SubscriptionsPage> Logger { get; set; }
    [Inject] private IJSRuntime JSRuntime { get; set; }
    [Inject] private IProductsMS ProductService { get; set; }
    [Inject] private ICartService CartService { get; set; }
    [Inject] private ISnackbar Snackbar { get; set; }
    [Inject] private NavigationManager NavigationManager { get; set; }

    SubscriptionsDTO SubsDTO = null;
    Guid? UserId = null;

    protected override async Task OnInitializedAsync()
    {
        SubsDTO = await ProductService.GetSubscriptions();
        CartService.OnCartUpdated += ShoppingCartUpdated;
        CartService.OnSubscriptionSwapped += ShowSwapNotification;
    }

    void IDisposable.Dispose()
    {
        CartService.OnCartUpdated -= ShoppingCartUpdated;
        CartService.OnSubscriptionSwapped -= ShowSwapNotification;
    }

    private void ShoppingCartUpdated()
    {
        StateHasChanged();
    }

    /// <summary>
    /// Called by CartService.OnSubscriptionSwapped when the user selects a new
    /// subscription tier that replaces the one already in their cart. Shows a
    /// snackbar naming both the removed and added subscriptions.
    /// </summary>
    private void ShowSwapNotification(Guid previousProductId, Guid newProductId)
    {
        var previousSub = SubsDTO?.Subs.FirstOrDefault(s => s.Id == previousProductId);
        var newSub = SubsDTO?.Subs.FirstOrDefault(s => s.Id == newProductId);
        if (previousSub != null && newSub != null)
        {
            Snackbar.Add(
                $"'{previousSub.Name}' has been replaced with '{newSub.Name}' in your cart.",
                Severity.Info);
        }
    }
}
