using static MudBlazor.CategoryTypes;

namespace BlazorApp1.Models;

public enum ProductTypes
{
    Unknown,
    Subscription,
    VirtualMachine,
    DedicatedServer,
    CustomVirtualMachine
}

public class ShoppingCartDTO
{
    public Guid Id { get; set; }

    public Guid? UserId { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid? PromoCodeId { get; set; }

    public List<ItemDTO> Items { get; set; }

    public decimal Discount { get; set; }

    public decimal TotalPrice
    {
        get
        {
            decimal total = default(decimal);
            Items.ForEach(delegate (ItemDTO i)
            {
                total += i.TotalPrice;
            });
            total -= Discount;
            return Math.Max(total, 0m);
        }
    }

    public ShoppingCartDTO()
    {
        if (Items == null)
        {
            Items = new List<ItemDTO>();
        }
    }
}
public class ItemsDTO
{
    public List<ItemDTO> Items { get; set; }
}
public class ItemDTO
{
    public Guid Id { get; set; }

    public Guid ShoppingCartId { get; set; }

    public Guid ProductId { get; set; }

    public uint Priority { get; set; }

    public Guid? LocationId { get; set; }

    public Guid? RelatedProductId { get; set; }

    public ProductTypes Type { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal Discount { get; set; }

    public uint Quantity { get; set; }

    public bool HasChanged { get; set; }

    public uint Ram { get; set; }

    public uint Cores { get; set; }

    public uint Storage { get; set; }

    public uint BackupStorage { get; set; }

    public DateTimeOffset Created { get; set; }

    public decimal TotalDiscount => Discount * (decimal)Quantity;

    public decimal TotalPriceNoDiscount => Math.Max(UnitPrice * (decimal)Quantity, 0m);

    public decimal TotalPrice => Math.Max((UnitPrice - Discount) * (decimal)Quantity, 0m);
}


public static class CartItemExtensions
{
    public static ItemDTO ConvertToCartItem(this SubscriptionDTO subscription)
    {
        return new ItemDTO()
        {
            Discount = subscription.Discount,
            ProductId = subscription.Id,
            Type = ProductTypes.Subscription,
            Quantity = 1,
            UnitPrice = subscription.PricePerUnit,
            Priority = subscription.Priority,
        };
    }

    public static ItemDTO ConvertToCartItem(this VirtualMachineDTO virtualMachine)
    {
        return new ItemDTO()
        {
            Discount = 0M,
            ProductId = virtualMachine.Id,
            Type = ProductTypes.VirtualMachine,
            Quantity = virtualMachine.Quantity,
            UnitPrice = virtualMachine.PricePerUnit,
            BackupStorage = virtualMachine.BackupStorage,
            Ram = virtualMachine.Ram,
            Cores = virtualMachine.Cores,
            Storage = virtualMachine.Storage,
            RelatedProductId = virtualMachine.SubscriptionId,
            Priority = virtualMachine.Priority,
        };
    }

    /// <summary>
    /// Builds the cart line for a custom server. The price here is for display only:
    /// the Carts API re-quotes custom servers and overwrites UnitPrice.
    /// </summary>
    public static ItemDTO ConvertToCartItem(this CustomVmQuoteDTO quote, Guid customVmProductId, uint quantity)
    {
        return new ItemDTO()
        {
            Discount = 0M,
            ProductId = customVmProductId,
            Type = ProductTypes.CustomVirtualMachine,
            Quantity = quantity,
            UnitPrice = quote.UnitPrice,
            Ram = (uint)quote.Configuration.Ram,
            Cores = (uint)quote.Configuration.Cores,
            Storage = (uint)quote.Configuration.Storage,
            BackupStorage = (uint)quote.Configuration.BackupStorage,
            RelatedProductId = quote.IncludedSubscription?.Id,
            Priority = quote.IncludedSubscription?.Priority ?? 0,
        };
    }
}
