using BlazorApp1.Models;
using System.Text.Json;
using System.Net.Http.Json;

namespace BlazorApp1.Services;

public class ProductsMS : IProductsMS
{
    public string ServiceName => typeof(ProductsMS).Name;
    private HttpClient Client { get; set; }

    public ProductsMS(HttpClient client)
    {
        Client = client;
    }

    public async Task<SubscriptionsDTO> GetSubscriptions()
    {
        try
        {
            var response = await Client.GetAsync("/products/subscriptions");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<SubscriptionsDTO>() ?? new SubscriptionsDTO();
        }
        catch (Exception ex)
        {
            // Log exception if necessary
            return new SubscriptionsDTO();
        }
    }

    public async Task<VirtualMachinesDTO> GetVirtualMachines()
    {
        try
        {
            var response = await Client.GetAsync($"/products/virtualmachines");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<VirtualMachinesDTO>() ?? new VirtualMachinesDTO();
        }
        catch (Exception ex)
        {
            // Log exception if necessary
            return new VirtualMachinesDTO();
        }
    }

    public async Task<VirtualMachineDTO> GetVirtualMachine(Guid productId)
    {
        try
        {
            var response = await Client.GetAsync($"/products/virtualmachines/{productId}");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<VirtualMachineDTO>() ?? new VirtualMachineDTO();
        }
        catch (Exception ex)
        {
            // Log exception if necessary
            return new VirtualMachineDTO();
        }
    }

    // The options never change while the app runs, so fetch them once and share them.
    private static CustomVmOptionsDTO? _customVmOptions;

    public async Task<CustomVmOptionsDTO?> GetCustomVmOptions(CancellationToken cancellationToken = default)
    {
        if (_customVmOptions != null)
        {
            return _customVmOptions;
        }

        try
        {
            var response = await Client.GetAsync("/products/customvm", cancellationToken);
            response.EnsureSuccessStatusCode();
            _customVmOptions = await response.Content.ReadFromJsonAsync<CustomVmOptionsDTO>(cancellationToken);
            return _customVmOptions;
        }
        catch (Exception ex)
        {
            // Log exception if necessary
            return null;
        }
    }

    public async Task<CustomVmQuoteDTO?> QuoteCustomVm(CustomVmConfigurationDTO configuration, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await Client.PostAsync("/products/customvm/quote", JsonContent.Create(configuration), cancellationToken);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<CustomVmQuoteDTO>(cancellationToken);
        }
        catch (OperationCanceledException)
        {
            // A newer quote replaced this one; let the caller ignore it.
            throw;
        }
        catch (Exception ex)
        {
            // Log exception if necessary
            return null;
        }
    }

    public async Task<SubscriptionDTO> GetRelatedSubscription(Guid productId)
    {
        try
        {
            var response = await Client.GetAsync($"/products/{productId}/relatedsub");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<SubscriptionDTO>() ?? new SubscriptionDTO();
        }
        catch (Exception ex)
        {
            // Log exception if necessary
            return new SubscriptionDTO();
        }
    }
}

