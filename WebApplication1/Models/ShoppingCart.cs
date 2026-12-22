namespace WebApplication1.Models;

public class ShoppingCart
{
    public Guid Id { get; set; }

    public Guid? UserId { get; set; }

    public DateTimeOffset Created { get; set; }

    public List<Item> Items { get; set; }
}

public class ItemsDTO
{
    public List<Item> Items { get; set; }
}

public class Item
{
    public Guid Id { get; set; }

    public Guid ShoppingCartId { get; set; }

    public Guid ProductId { get; set; }

    public uint Priority { get; set; }

    public Guid? RelatedProductId { get; set; }

    public ProductTypes Type { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal Discount { get; set; }

    public uint Quantity { get; set; }

    public uint Ram { get; set; }

    public uint Cores { get; set; }

    public uint Storage { get; set; }

    public uint BackupStorage { get; set; }

    public DateTimeOffset Created { get; set; }
}
public enum ProductTypes
{
    Unknown,
    Subscription,
    VirtualMachine,
    DedicatedServer,
    CustomVirtualMachine
}