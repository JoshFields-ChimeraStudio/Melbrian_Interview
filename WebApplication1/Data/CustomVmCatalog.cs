using WebApplication1.Models;

namespace WebApplication1.Data;

/// <summary>
/// The custom server product and its limits and prices. Kept in code (not the database)
/// so the challenge stays easy to read; in the real Products service this would be data.
/// </summary>
public static class CustomVmCatalog
{
    public static readonly Guid ProductId = Guid.Parse("5E3C9A7D-2B14-4F6E-9C81-7A0D3B6E2F45");

    public static CustomVmOptions Options { get; } = new()
    {
        ProductId = ProductId,
        Name = "Custom Server",
        ImageUrl = "assets/images/temp/box3.png",
        BasePrice = 3.99m,
        Ram = new ResourceRange { Min = 1, Max = 32, Step = 1, Default = 4, PricePerUnit = 3.00m, Unit = "GB" },
        Cores = new ResourceRange { Min = 1, Max = 16, Step = 1, Default = 2, PricePerUnit = 0.75m, Unit = "vCPU" },
        Storage = new ResourceRange { Min = 8, Max = 512, Step = 8, Default = 32, PricePerUnit = 0.04m, Unit = "GB" },
        BackupStorage = new ResourceRange { Min = 0, Max = 1024, Step = 16, Default = 64, PricePerUnit = 0.02m, Unit = "GB" },
        MaxBackupToStorageRatio = 2,
    };
}
