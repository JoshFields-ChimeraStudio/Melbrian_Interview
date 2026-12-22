using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using WebApplication1.Models;

namespace WebApplication1.Data;

public class QuetzData : DbContext
{
    public QuetzData(DbContextOptions<QuetzData> options) : base(options) { }

    public DbSet<ShoppingCart> ShoppingCarts { get; set; }
    public DbSet<Item> Items { get; set; }

    public DbSet<Subscription> Subscriptions { get; set; }
    public DbSet<VirtualMachine> VirtualMachines { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new ItemMap());
        modelBuilder.ApplyConfiguration(new ShoppingCartMap());
        modelBuilder.ApplyConfiguration(new VirtualMachineMap());
        modelBuilder.ApplyConfiguration(new SubscriptionMap());
    }
}

public class ShoppingCartMap : IEntityTypeConfiguration<ShoppingCart>
{
    public void Configure(EntityTypeBuilder<ShoppingCart> builder)
    {
        builder.ToTable("carts");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .HasColumnName("Id");

        builder.Property(p => p.UserId)
            .HasColumnName("UserId");

        builder.Property(p => p.Created)
            .HasColumnName("Created")
            .IsRequired();

        builder.HasMany(p => p.Items)
            .WithOne();
    }
}

public class ItemMap : IEntityTypeConfiguration<Item>
{
    public void Configure(EntityTypeBuilder<Item> builder)
    {
        builder.ToTable("items");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .HasColumnName("Id");

        builder.Property(p => p.ShoppingCartId)
            .HasColumnName("ShoppingCartId")
            .IsRequired();

        builder.Property(p => p.ProductId)
            .HasColumnName("ProductId")
            .IsRequired();

        builder.Property(p => p.Priority)
            .HasColumnName("Priority")
            .IsRequired();

        builder.Property(p => p.RelatedProductId)
            .HasColumnName("RelatedProductId");

        builder.Property(p => p.Type)
            .HasColumnName("Type")
            .IsRequired();

        builder.Property(p => p.UnitPrice)
            .HasColumnName("UnitPrice")
            .HasPrecision(13, 4)
            .IsRequired();

        builder.Property(p => p.Discount)
            .HasColumnName("Discount")
            .HasPrecision(13, 4)
            .IsRequired();

        builder.Property(p => p.Quantity)
            .HasColumnName("Quantity")
            .IsRequired();

        builder.Property(p => p.Ram)
            .HasColumnName("Ram")
            .IsRequired();

        builder.Property(p => p.Cores)
            .HasColumnName("Cores")
            .IsRequired();

        builder.Property(p => p.Storage)
            .HasColumnName("Storage")
            .IsRequired();

        builder.Property(p => p.BackupStorage)
            .HasColumnName("BackupStorage")
            .IsRequired();

        builder.Property(p => p.Created)
            .HasColumnName("Created")
            .IsRequired();
    }
}

public class SubscriptionMap : IEntityTypeConfiguration<Subscription>
{
    public void Configure(EntityTypeBuilder<Subscription> builder)
    {
        builder.ToView("subscriptions_view");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .HasColumnName("id");

        builder.Property(p => p.Name)
            .HasColumnName("name")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(p => p.Description)
            .HasColumnName("description")
            .HasMaxLength(1024)
            .IsRequired();

        builder.Property(p => p.ImageUrl)
            .HasColumnName("imageUrl")
            .HasMaxLength(1024)
            .IsRequired();

        builder.Property(p => p.PricePerUnit)
            .HasColumnName("pricePerUnit")
            .HasPrecision(13, 4)
            .IsRequired();

        builder.Property(p => p.Instances)
            .HasColumnName("instances")
            .IsRequired();

        builder.Property(p => p.Priority)
            .HasColumnName("Priority")
            .IsRequired();
    }
}

public class VirtualMachineMap : IEntityTypeConfiguration<VirtualMachine>
{
    public void Configure(EntityTypeBuilder<VirtualMachine> builder)
    {
        builder.ToView("virtualmachines_view");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .HasColumnName("id");

        builder.Property(p => p.Name)
            .HasColumnName("name")
            .IsRequired();

        builder.Property(p => p.ImageUrl)
            .HasColumnName("imageUrl")
            .IsRequired();

        builder.Property(p => p.PricePerUnit)
            .HasColumnName("pricePerUnit")
            .HasPrecision(13, 4)
            .IsRequired();

        builder.Property(p => p.Ram)
            .HasColumnName("ram")
            .IsRequired();

        builder.Property(p => p.Cores)
            .HasColumnName("Cores")
            .IsRequired();

        builder.Property(p => p.Storage)
            .HasColumnName("Storage")
            .IsRequired();

        builder.Property(p => p.BackupStorage)
            .HasColumnName("BackupStorage")
            .IsRequired();

        builder.Property(p => p.SubscriptionId)
            .HasColumnName("subscriptionId")
            .IsRequired();

        builder.Property(p => p.Priority)
            .HasColumnName("Priority")
            .IsRequired();
    }
}