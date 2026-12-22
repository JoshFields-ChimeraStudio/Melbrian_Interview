using BlazorApp1.Models;
using BlazorApp1.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorApp1.Components.Shared;

public partial class ShoppingCartComponent
{
    [Inject] private ILogger<ShoppingCartComponent> Logger { get; set; }
    [Inject] private ICartService CartService { get; set; }

    [Parameter] public ShoppingCartDTO? ShoppingCart { get; set; }
    [Parameter] public bool IsProcessing { get; set; }

    protected override async Task OnInitializedAsync()
    {
    }
}
