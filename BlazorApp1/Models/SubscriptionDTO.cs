namespace BlazorApp1.Models;


public class SubscriptionsDTO
{
    public List<SubscriptionDTO> Subs { get; set; }
}

public class SubscriptionDTO
{
    public Guid Id { get; set; }

    public string Name { get; set; }

    public string Description { get; set; }

    public string ImageUrl { get; set; }

    public string ImageText { get; set; }

    public decimal PricePerUnit { get; set; }

    public uint Priority { get; set; }

    public uint Instances { get; set; }

    public decimal Discount { get; set; }

    public bool UserSet { get; set; }

    public uint Quantity { get; set; }

    public decimal TotalPrice => Math.Max(PricePerUnit - Discount, 0m) * (decimal)Quantity;

    public bool IsUnlimited => Instances == 0;
}