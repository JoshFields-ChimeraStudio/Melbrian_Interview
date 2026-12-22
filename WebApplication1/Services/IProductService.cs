using WebApplication1.Models;

namespace WebApplication1.Services;

public interface IProductService
{
    Task<Subscriptions> GetSubscriptions();
    Task<Subscription> GetRelatedSubscription(Guid productId);
    Task<VirtualMachines> GetVirtualMachines();
    Task<VirtualMachine> GetVirtualMachine(Guid productId);

    CustomVmOptions GetCustomVmOptions();
    Task<CustomVmQuote> QuoteCustomVm(CustomVmConfiguration configuration, CancellationToken cancellationToken);
}