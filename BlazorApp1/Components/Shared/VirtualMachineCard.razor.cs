using BlazorApp1.Models;
using BlazorApp1.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorApp1.Components.Shared;

/// <summary>
/// A server line in the cart. Handles both pre-built servers (looked up by ProductId)
/// and custom servers (whose specs live on the cart item itself).
/// </summary>
public partial class VirtualMachineCard
{
    [Inject] private ILogger<VirtualMachineCard> Logger { get; set; }
    [Inject] private IProductsMS ProductService { get; set; }
    [Inject] private ICartService CartService { get; set; }

    [Parameter] public ItemDTO CartItem { get; set; }
    [Parameter] public bool IsProcessing { get; set; }

    private string? DisplayName { get; set; }
    private string? ImageUrl { get; set; }
    private bool IsCustom => CartItem.Type == ProductTypes.CustomVirtualMachine;

    /// <summary>Specs are stored on every server line, so the summary works for both types.</summary>
    private string Specs =>
        $"{CartItem.Ram} GB RAM · {CartItem.Cores} vCPUs · {CartItem.Storage} GB SSD · {CartItem.BackupStorage} GB backup";

    protected override async Task OnInitializedAsync()
    {
        if (IsCustom)
        {
            var options = await ProductService.GetCustomVmOptions();
            DisplayName = options?.Name ?? "Custom Server";
            ImageUrl = options?.ImageUrl;
        }
        else
        {
            var vm = await ProductService.GetVirtualMachine(CartItem.ProductId);
            DisplayName = vm.Name;
            ImageUrl = vm.ImageUrl;
        }
    }

    public async Task MinusQuantity()
    {
        if (CartItem.Quantity <= 1)
        {
            return;
        }

        CartItem.Quantity--;
        await CartService.UpdateItem(CartItem);
    }

    public async Task PlusQuantity()
    {
        CartItem.Quantity++;
        await CartService.UpdateItem(CartItem);
    }

    public async Task Remove()
    {
        try
        {
            await CartService.RemoveServer(CartItem);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Failed to remove server from cart");
        }
    }
}
