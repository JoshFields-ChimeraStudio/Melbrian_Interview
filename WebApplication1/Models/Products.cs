namespace WebApplication1.Models;

public class Subscription
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string ImageUrl { get; set; }
    public decimal PricePerUnit { get; set; }
    public uint Priority { get; set; }
    public uint Instances { get; set; }
}

public class Subscriptions
{
    public List<Subscription> Subs { get; set; }
}

public class VirtualMachine
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string ImageUrl { get; set; }
    public decimal PricePerUnit { get; set; }
    public uint Ram { get; set; }
    public uint Cores { get; set; }
    public uint Storage { get; set; }
    public uint BackupStorage { get; set; }
    public Guid SubscriptionId { get; set; }
    public uint Priority { get; set; }
}
public class VirtualMachines
{
    public List<VirtualMachine> VMs { get; set; }
}