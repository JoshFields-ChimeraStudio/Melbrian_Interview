using BlazorApp1.Components.Pages.Dialogs;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.Extensions.Options;
using MudBlazor;

namespace BlazorApp1.Services;

public class CheckoutService : ICheckoutService
{
    private readonly ILogger<CheckoutService> _logger;
    private readonly ICartService _cartService;
    private readonly IDialogService _dialogService;

    public CheckoutService(ILogger<CheckoutService> logger,
    ICartService cartService,
    IDialogService dialogService)
    {
        _logger = logger;
        _cartService = cartService;
        _dialogService = dialogService;
    }

    public async Task<IDialogReference> ShowCheckoutDialog()
    {
        var options = new DialogOptions
        {
            CloseOnEscapeKey = true,
            CloseButton = true,
            NoHeader = false,
            BackdropClick = true,
            Position = DialogPosition.Center,
            MaxWidth = MaxWidth.Large,
            FullWidth = true
        };

        return await _dialogService.ShowAsync<CheckoutDialog>(string.Empty, options);
    }
}
