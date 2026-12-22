using System.Globalization;

namespace BlazorApp1.Models;

/// <summary>Formats prices the same way as the rest of the Storefront (US dollars).</summary>
public static class Currency
{
    private static readonly CultureInfo UsCulture = CultureInfo.CreateSpecificCulture("en-US");

    public static string Format(decimal value) => value.ToString("C", UsCulture);
}
