using BlazorApp1.Models;

namespace BlazorApp1.Services;

public interface IProductsMS
{
    Task<SubscriptionsDTO> GetSubscriptions();
    Task<VirtualMachinesDTO> GetVirtualMachines();
    Task<VirtualMachineDTO> GetVirtualMachine(Guid productId);
    Task<SubscriptionDTO> GetRelatedSubscription(Guid productId);

    /// <summary>Builder limits and prices, or null if the Products service could not be reached.</summary>
    Task<CustomVmOptionsDTO?> GetCustomVmOptions(CancellationToken cancellationToken = default);

    /// <summary>Validates and prices a configuration, or returns null if the request failed.</summary>
    Task<CustomVmQuoteDTO?> QuoteCustomVm(CustomVmConfigurationDTO configuration, CancellationToken cancellationToken = default);
}