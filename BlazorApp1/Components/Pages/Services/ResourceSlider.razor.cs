using BlazorApp1.Models;
using Microsoft.AspNetCore.Components;

namespace BlazorApp1.Components.Pages.Services;

public partial class ResourceSlider
{
    [Parameter, EditorRequired] public string Label { get; set; } = string.Empty;
    [Parameter] public string Icon { get; set; } = string.Empty;
    [Parameter, EditorRequired] public ResourceRangeDTO Range { get; set; } = new();

    [Parameter] public int Value { get; set; }
    [Parameter] public EventCallback<int> ValueChanged { get; set; }

    /// <summary>Validation message from the server's quote, shown under the slider.</summary>
    [Parameter] public string? Error { get; set; }
    [Parameter] public bool Disabled { get; set; }

    private readonly string LabelId = $"resource-{Guid.NewGuid():N}";

    private Task OnValueChanged(int value)
    {
        return value == Value ? Task.CompletedTask : ValueChanged.InvokeAsync(value);
    }
}
