using BlazorApp1.Models;
using BlazorApp1.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using MudBlazor;

namespace BlazorApp1.Components.Pages.Services;

public partial class ServerHostingPage : IDisposable
{
    [Inject] private ILogger<ServerHostingPage> Logger { get; set; }
    [Inject] private ICartService CartService { get; set; }
    [Inject] private IProductsMS ProductService { get; set; }
    [Inject] private ISnackbar Snackbar { get; set; }

    private VirtualMachinesDTO VMs { get; set; }
    private SubscriptionsDTO SubsDTO { get; set; }
    private SubscriptionDTO BaseSub { get; set; }

    protected override async Task OnInitializedAsync()
    {
        CartService.OnCartUpdated += ShoppingCartUpdated;
        CartService.OnSubscriptionSwapped += ShowSwapNotification;

        SubsDTO = await ProductService.GetSubscriptions();
        BaseSub = SubsDTO.Subs.FirstOrDefault();

        VMs = await ProductService.GetVirtualMachines();
        VMs.VMs = VMs.VMs.OrderBy(v => v.Priority).ToList();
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
    /// Called by CartService.OnSubscriptionSwapped when adding a server replaces
    /// an existing subscription in the cart. Informs the user their previous
    /// subscription was swapped out by the server's included subscription.
    /// </summary>
    private void ShowSwapNotification(Guid previousProductId, Guid newProductId)
    {
        var previousSub = SubsDTO?.Subs.FirstOrDefault(s => s.Id == previousProductId);
        if (previousSub != null)
        {
            Snackbar.Add(
                $"'{previousSub.Name}' has been replaced by your server's included subscription.",
                Severity.Info);
        }
    }
}
