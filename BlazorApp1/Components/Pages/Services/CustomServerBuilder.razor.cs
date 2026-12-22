using BlazorApp1.Models;
using BlazorApp1.Services;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace BlazorApp1.Components.Pages.Services;

/// <summary>
/// Lets a customer pick RAM, vCPUs, storage and backups for a server, shows a live price
/// from the Products API, and adds the build to the cart with its included subscription.
/// </summary>
public partial class CustomServerBuilder : IDisposable
{
    /// <summary>Wait this long after the last change before asking the API for a price.</summary>
    private const int QuoteDebounceMs = 250;
    private const uint MaxQuantity = 99;

    [Inject] private ILogger<CustomServerBuilder> Logger { get; set; }
    [Inject] private IProductsMS ProductService { get; set; }
    [Inject] private ICartService CartService { get; set; }
    [Inject] private ISnackbar Snackbar { get; set; }

    private CustomVmOptionsDTO? Options { get; set; }
    private CustomVmConfigurationDTO Config { get; set; } = new();
    private CustomVmQuoteDTO? Quote { get; set; }
    private uint Quantity { get; set; } = 1;

    private bool IsLoading { get; set; } = true;
    private bool IsQuoting { get; set; }
    private bool QuoteFailed { get; set; }
    private bool IsAdding { get; set; }

    private CancellationTokenSource? _quoteCts;
    private readonly CancellationTokenSource _disposedCts = new();

    /// <summary>The quote, but only if it is for exactly what is on screen.</summary>
    private CustomVmQuoteDTO? CurrentQuote => Config.Matches(Quote?.Configuration) ? Quote : null;

    private bool IsQuoteStale => IsQuoting || CurrentQuote == null;

    private bool CanAddToCart =>
        !IsAdding
        && !IsQuoteStale
        && CurrentQuote is { IsValid: true, IncludedSubscription: not null };

    protected override async Task OnInitializedAsync()
    {
        await LoadOptions();
    }

    public void Dispose()
    {
        _quoteCts?.Cancel();
        _quoteCts?.Dispose();
        _disposedCts.Cancel();
        _disposedCts.Dispose();
    }

    private async Task LoadOptions()
    {
        IsLoading = true;
        try
        {
            Options = await ProductService.GetCustomVmOptions(_disposedCts.Token);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        IsLoading = false;

        if (Options != null)
        {
            Config = CustomVmConfigurationDTO.Defaults(Options);
            await RequestQuote();
        }
    }

    private string? FieldError(string field) => CurrentQuote?.ErrorFor(field);

    private Task OnConfigChanged() => RequestQuote(debounce: true);

    /// <summary>
    /// Asks the API to price the current configuration. A newer request cancels an older one,
    /// so dragging a slider sends one request when it settles and a slow, out-of-date
    /// response can never overwrite a newer one.
    /// </summary>
    private async Task RequestQuote(bool debounce = false)
    {
        _quoteCts?.Cancel();
        _quoteCts?.Dispose();
        _quoteCts = CancellationTokenSource.CreateLinkedTokenSource(_disposedCts.Token);
        var token = _quoteCts.Token;

        IsQuoting = true;
        QuoteFailed = false;

        try
        {
            if (debounce)
            {
                await Task.Delay(QuoteDebounceMs, token);
            }

            var quote = await ProductService.QuoteCustomVm(Config.Copy(), token);
            if (token.IsCancellationRequested)
            {
                return;
            }

            Quote = quote;
            QuoteFailed = quote == null;
            IsQuoting = false;
        }
        catch (OperationCanceledException)
        {
            // Superseded by a newer request; that request will update the UI.
        }
    }

    private async Task ApplyPreset(VirtualMachineDTO preset)
    {
        Config = new CustomVmConfigurationDTO
        {
            Ram = Options!.Ram.Clamp((int)preset.Ram),
            Cores = Options.Cores.Clamp((int)preset.Cores),
            Storage = Options.Storage.Clamp((int)preset.Storage),
            BackupStorage = Options.BackupStorage.Clamp((int)preset.BackupStorage),
        };
        await RequestQuote();
    }

    private async Task ResetToDefaults()
    {
        Config = CustomVmConfigurationDTO.Defaults(Options!);
        await RequestQuote();
    }

    private void DecreaseQuantity() => Quantity = Math.Max(1, Quantity - 1);

    private void IncreaseQuantity() => Quantity = Math.Min(MaxQuantity, Quantity + 1);

    private async Task AddToCart()
    {
        if (!CanAddToCart)
        {
            return;
        }

        IsAdding = true;
        try
        {
            var quote = CurrentQuote!;
            var item = quote.ConvertToCartItem(Options!.ProductId, Quantity);
            await CartService.AddServer(item, quote.IncludedSubscription!);

            Snackbar.Add(
                Quantity == 1 ? "Custom server added to your cart." : $"{Quantity} custom servers added to your cart.",
                Severity.Success);
            Quantity = 1;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Failed to add custom server to cart");
            Snackbar.Add("We couldn't add your server to the cart. Please try again.", Severity.Error);
        }
        finally
        {
            IsAdding = false;
        }
    }
}
