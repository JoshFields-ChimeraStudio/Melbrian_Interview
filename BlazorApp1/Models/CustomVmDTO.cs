namespace BlazorApp1.Models;

/// <summary>The range a customer may choose for one resource. Mirrors the API's ResourceRange.</summary>
public class ResourceRangeDTO
{
    public int Min { get; set; }
    public int Max { get; set; }
    public int Step { get; set; }
    public int Default { get; set; }
    public decimal PricePerUnit { get; set; }
    public string Unit { get; set; } = string.Empty;

    public int Clamp(int value)
    {
        var clamped = Math.Clamp(value, Min, Max);
        // Snap to the nearest valid step so presets always land on an allowed value.
        return Step > 1 ? Min + (int)Math.Round((clamped - Min) / (double)Step) * Step : clamped;
    }
}

/// <summary>Builder limits and prices. Returned by GET /products/customvm.</summary>
public class CustomVmOptionsDTO
{
    public Guid ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public decimal BasePrice { get; set; }
    public ResourceRangeDTO Ram { get; set; } = new();
    public ResourceRangeDTO Cores { get; set; } = new();
    public ResourceRangeDTO Storage { get; set; } = new();
    public ResourceRangeDTO BackupStorage { get; set; } = new();
    public int MaxBackupToStorageRatio { get; set; }
}

/// <summary>The resources the customer has picked.</summary>
public class CustomVmConfigurationDTO
{
    public int Ram { get; set; }
    public int Cores { get; set; }
    public int Storage { get; set; }
    public int BackupStorage { get; set; }

    public CustomVmConfigurationDTO Copy() => (CustomVmConfigurationDTO)MemberwiseClone();

    public bool Matches(CustomVmConfigurationDTO? other) =>
        other != null
        && Ram == other.Ram
        && Cores == other.Cores
        && Storage == other.Storage
        && BackupStorage == other.BackupStorage;

    public static CustomVmConfigurationDTO Defaults(CustomVmOptionsDTO options) => new()
    {
        Ram = options.Ram.Default,
        Cores = options.Cores.Default,
        Storage = options.Storage.Default,
        BackupStorage = options.BackupStorage.Default,
    };
}

public class CustomVmPriceLineDTO
{
    public string Label { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Total { get; set; }
}

/// <summary>The server's price and validation result for a configuration.</summary>
public class CustomVmQuoteDTO
{
    public bool IsValid { get; set; }

    /// <summary>Errors keyed by field name: Ram, Cores, Storage, BackupStorage.</summary>
    public Dictionary<string, string> Errors { get; set; } = new();

    public CustomVmConfigurationDTO Configuration { get; set; } = new();
    public decimal UnitPrice { get; set; }
    public List<CustomVmPriceLineDTO> Breakdown { get; set; } = new();
    public SubscriptionDTO? IncludedSubscription { get; set; }

    public string? ErrorFor(string field) => Errors.TryGetValue(field, out var message) ? message : null;
}
