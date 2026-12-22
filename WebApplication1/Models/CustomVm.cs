namespace WebApplication1.Models;

/// <summary>
/// The range a customer may choose for one resource on the custom server builder.
/// </summary>
public class ResourceRange
{
    public uint Min { get; set; }
    public uint Max { get; set; }
    public uint Step { get; set; }
    public uint Default { get; set; }

    /// <summary>Monthly price for one unit of this resource (1 GB, 1 vCPU, ...).</summary>
    public decimal PricePerUnit { get; set; }

    /// <summary>Display unit, e.g. "GB" or "vCPU".</summary>
    public string Unit { get; set; } = string.Empty;
}

/// <summary>
/// Everything the UI needs to render the custom server builder.
/// Returned by GET /products/customvm.
/// </summary>
public class CustomVmOptions
{
    /// <summary>The single catalog product that every custom server line item points to.</summary>
    public Guid ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;

    /// <summary>Flat monthly fee charged for every custom server before resources are added.</summary>
    public decimal BasePrice { get; set; }

    public ResourceRange Ram { get; set; } = new();
    public ResourceRange Cores { get; set; } = new();
    public ResourceRange Storage { get; set; } = new();
    public ResourceRange BackupStorage { get; set; } = new();

    /// <summary>Backup storage may be at most this many times the primary storage.</summary>
    public uint MaxBackupToStorageRatio { get; set; }
}

/// <summary>
/// The resources a customer picked. Sent to POST /products/customvm/quote.
/// </summary>
public class CustomVmConfiguration
{
    public uint Ram { get; set; }
    public uint Cores { get; set; }
    public uint Storage { get; set; }
    public uint BackupStorage { get; set; }
}

/// <summary>One line of the price breakdown shown under the quote.</summary>
public class CustomVmPriceLine
{
    public string Label { get; set; } = string.Empty;
    public uint Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Total { get; set; }
}

/// <summary>
/// The server's answer for a configuration. The server is the only place prices are
/// calculated: the UI displays this, and the cart re-quotes when the item is added.
/// </summary>
public class CustomVmQuote
{
    public bool IsValid { get; set; }

    /// <summary>
    /// Validation errors keyed by field name (Ram, Cores, Storage, BackupStorage)
    /// so the UI can show each message under the right control.
    /// </summary>
    public Dictionary<string, string> Errors { get; set; } = new();

    public CustomVmConfiguration Configuration { get; set; } = new();

    /// <summary>Monthly price for one server with this configuration. 0 when invalid.</summary>
    public decimal UnitPrice { get; set; }

    public List<CustomVmPriceLine> Breakdown { get; set; } = new();

    /// <summary>
    /// The subscription included free with this server, chosen from the pre-built server
    /// with the most RAM that does not exceed this configuration's RAM.
    /// </summary>
    public Subscription? IncludedSubscription { get; set; }
}
