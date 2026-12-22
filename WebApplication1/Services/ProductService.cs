using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Services;

public class ProductService : IProductService
{
    private readonly QuetzData _productContext;

    public ProductService(QuetzData productContext)
    {
        _productContext = productContext;
    }

    public async Task<Subscriptions> GetSubscriptions()
    {
        try
        {
            var subs = await _productContext.Subscriptions
                .OrderBy(s => s.Priority)
                .ToListAsync();

            return new Subscriptions
            {
                Subs = subs,
            };

        }
        catch (Exception ex)
        {

        }
        return null;
    }

    public async Task<Subscription> GetRelatedSubscription(Guid productId)
    {
        Guid? subId = null;
        subId = await _productContext.VirtualMachines
            .Where(vm => vm.Id == productId)
            .Select(vm => vm.SubscriptionId)
            .FirstOrDefaultAsync();

        return await _productContext.Subscriptions
            .Where(s => s.Id == subId)
            .FirstOrDefaultAsync();
    }

    public async Task<VirtualMachines> GetVirtualMachines()
    {
        var machines = await _productContext.VirtualMachines
            .OrderBy(s => s.Priority)
            .ToListAsync();

        return new VirtualMachines
        {
            VMs = machines,
        };
    }

    public Task<VirtualMachine> GetVirtualMachine(Guid productId)
    {
        return _productContext.VirtualMachines
            .Where(vm => vm.Id == productId)
            .FirstOrDefaultAsync();
    }

    public CustomVmOptions GetCustomVmOptions()
    {
        return CustomVmCatalog.Options;
    }

    public async Task<CustomVmQuote> QuoteCustomVm(CustomVmConfiguration configuration, CancellationToken cancellationToken)
    {
        var options = CustomVmCatalog.Options;
        var quote = new CustomVmQuote { Configuration = configuration };

        ValidateRange(quote, nameof(CustomVmConfiguration.Ram), "RAM", configuration.Ram, options.Ram);
        ValidateRange(quote, nameof(CustomVmConfiguration.Cores), "vCPUs", configuration.Cores, options.Cores);
        ValidateRange(quote, nameof(CustomVmConfiguration.Storage), "Storage", configuration.Storage, options.Storage);
        ValidateRange(quote, nameof(CustomVmConfiguration.BackupStorage), "Backup storage", configuration.BackupStorage, options.BackupStorage);

        // Cross-field rule: backups can be at most N times the primary storage.
        uint maxBackup = configuration.Storage * options.MaxBackupToStorageRatio;
        if (!quote.Errors.ContainsKey(nameof(CustomVmConfiguration.BackupStorage))
            && configuration.BackupStorage > maxBackup)
        {
            quote.Errors[nameof(CustomVmConfiguration.BackupStorage)] =
                $"Backup storage can be at most {options.MaxBackupToStorageRatio}x your storage ({maxBackup} GB).";
        }

        quote.IsValid = quote.Errors.Count == 0;
        if (!quote.IsValid)
        {
            return quote;
        }

        quote.Breakdown = new List<CustomVmPriceLine>
        {
            PriceLine("Base server", 1, options.BasePrice),
            PriceLine($"RAM ({options.Ram.Unit})", configuration.Ram, options.Ram.PricePerUnit),
            PriceLine("vCPUs", configuration.Cores, options.Cores.PricePerUnit),
            PriceLine($"SSD storage ({options.Storage.Unit})", configuration.Storage, options.Storage.PricePerUnit),
            PriceLine($"Backup storage ({options.BackupStorage.Unit})", configuration.BackupStorage, options.BackupStorage.PricePerUnit),
        };
        quote.UnitPrice = quote.Breakdown.Sum(l => l.Total);

        // The included subscription follows the pre-built range: use the subscription of the
        // largest pre-built server whose RAM does not exceed this build's RAM.
        Guid? subscriptionId = await _productContext.VirtualMachines
            .Where(vm => vm.Ram <= configuration.Ram)
            .OrderByDescending(vm => vm.Ram)
            .Select(vm => (Guid?)vm.SubscriptionId)
            .FirstOrDefaultAsync(cancellationToken);

        quote.IncludedSubscription = subscriptionId is null
            ? await _productContext.Subscriptions.OrderBy(s => s.Priority).FirstOrDefaultAsync(cancellationToken)
            : await _productContext.Subscriptions.FirstOrDefaultAsync(s => s.Id == subscriptionId, cancellationToken);

        return quote;
    }

    private static void ValidateRange(CustomVmQuote quote, string field, string label, uint value, ResourceRange range)
    {
        if (value < range.Min || value > range.Max)
        {
            quote.Errors[field] = $"{label} must be between {range.Min} and {range.Max} {range.Unit}.";
        }
        else if (range.Step > 1 && (value - range.Min) % range.Step != 0)
        {
            quote.Errors[field] = $"{label} must be in steps of {range.Step} {range.Unit}.";
        }
    }

    private static CustomVmPriceLine PriceLine(string label, uint quantity, decimal unitPrice)
    {
        return new CustomVmPriceLine
        {
            Label = label,
            Quantity = quantity,
            UnitPrice = unitPrice,
            Total = Math.Round(unitPrice * quantity, 2, MidpointRounding.AwayFromZero),
        };
    }
}
