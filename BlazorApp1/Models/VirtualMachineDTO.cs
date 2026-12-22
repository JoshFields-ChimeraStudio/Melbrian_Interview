namespace BlazorApp1.Models;

public class VirtualMachinesDTO
{
    public List<VirtualMachineDTO> VMs { get; set; }
}

public class VirtualMachineDTO
{
    public Guid Id { get; set; }

    public string Name { get; set; }

    public string Description { get; set; }

    public string ImageUrl { get; set; }

    public string ImageText { get; set; }

    public decimal PricePerUnit { get; set; }

    public uint Priority { get; set; }

    public uint Ram { get; set; }

    public uint Cores { get; set; }

    public uint Storage { get; set; }

    public uint BackupStorage { get; set; }

    public bool ShowBanner { get; set; }

    public string BannerText { get; set; }

    public Guid SubscriptionId { get; set; }

    public uint Quantity { get; set; }

    public decimal TotalPrice => PricePerUnit * (decimal)Quantity;
}
