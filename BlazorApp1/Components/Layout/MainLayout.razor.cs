using BlazorApp1.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using MudBlazor;

namespace BlazorApp1.Components.Layout;

public partial class MainLayout
{
    [Inject] private ICartService CartService { get; set; }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            await CartService.Initialize();
        }

        await base.OnAfterRenderAsync(firstRender);
    }
}
