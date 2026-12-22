using MudBlazor;

namespace BlazorApp1.Services;

public interface ICheckoutService
{
    Task<IDialogReference> ShowCheckoutDialog();
}
