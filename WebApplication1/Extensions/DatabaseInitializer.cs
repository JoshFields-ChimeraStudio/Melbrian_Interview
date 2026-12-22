using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Extensions;

public static class DatabaseInitializer
{
    public static void SeedData(this QuetzData context)
    {
        context.Subscriptions.AddRange(new[]
        {
            new Subscription
            {
                Id = Guid.Parse("B4B4FE82-5F81-11EB-9134-195562EA7073"),
                Name = "Copper",
                Description = "5 game instances.",
                ImageUrl = "assets/images/temp/copper1.png",
                PricePerUnit = 4.99m,
                Instances = 5,
                Priority = 1,
            },
            new Subscription
            {
                Id = Guid.Parse("01E1F96A-5F82-11EB-9134-195562EA7073"),
                Name = "Silver",
                Description = "11 game instances at 5% off.",
                ImageUrl = "assets/images/temp/silver1.png",
                PricePerUnit = 9.99m,
                Instances = 11,
                Priority = 2,
            },
            new Subscription
            {
                Id = Guid.Parse("063AD230-5F82-11EB-9134-195562EA7073"),
                Name = "Gold",
                Description = "18 game instances at 15% off.",
                ImageUrl = "assets/images/temp/gold1.png",
                PricePerUnit = 14.99m,
                Instances = 18,
                Priority = 3,
            },
            new Subscription
            {
                Id = Guid.Parse("0AD313A7-5F82-11EB-9134-195562EA7073"),
                Name = "Platinum",
                Description = "Unlimited game instances.",
                ImageUrl = "assets/images/temp/platinum1.png",
                PricePerUnit = 19.99m,
                Instances = 0,
                Priority = 4,
            },
        });

        context.VirtualMachines.AddRange(new[]
        {
            new VirtualMachine
            {
                Id = Guid.Parse("8497C1F3-3CD7-45BD-BC0C-A0D87FE0681D"),
                Name = "1 GB Server",
                SubscriptionId = Guid.Parse("B4B4FE82-5F81-11EB-9134-195562EA7073"),
                ImageUrl = "assets/images/temp/box1.png",
                PricePerUnit = 4.9900m,
                Priority = 1,
                Ram = 1,
                Cores = 2,
                Storage = 8,
                BackupStorage = 16,
            },
            new VirtualMachine
            {
                Id = Guid.Parse("FDA84DFB-7F76-4365-8029-92E5AC174ED3"),
                Name = "2 GB Server",
                SubscriptionId = Guid.Parse("01E1F96A-5F82-11EB-9134-195562EA7073"),
                ImageUrl = "assets/images/temp/box1.png",
                PricePerUnit = 9.9900m,
                Priority = 2,
                Ram = 2,
                Cores = 2,
                Storage = 16,
                BackupStorage = 32,
            },
            new VirtualMachine
            {
                Id = Guid.Parse("9679792A-E11C-4D74-847E-169C2E6581F8"),
                Name = "3 GB Server",
                SubscriptionId = Guid.Parse("063AD230-5F82-11EB-9134-195562EA7073"),
                ImageUrl = "assets/images/temp/box1.png",
                PricePerUnit = 14.9900m,
                Priority = 3,
                Ram = 3,
                Cores = 2,
                Storage = 24,
                BackupStorage = 48,
            },
            new VirtualMachine
            {
                Id = Guid.Parse("737FB0FF-741C-4229-9D58-BC609E3DC2F6"),
                Name = "4 GB Server",
                SubscriptionId = Guid.Parse("0AD313A7-5F82-11EB-9134-195562EA7073"),
                ImageUrl = "assets/images/temp/box1.png",
                PricePerUnit = 19.9900m,
                Priority = 4,
                Ram = 4,
                Cores = 2,
                Storage = 32,
                BackupStorage = 64,
            },
            new VirtualMachine
            {
                Id = Guid.Parse("A144D516-49DD-47F4-9981-31E19BA2E46C"),
                Name = "6 GB Server",
                SubscriptionId = Guid.Parse("0AD313A7-5F82-11EB-9134-195562EA7073"),
                ImageUrl = "assets/images/temp/box1.png",
                PricePerUnit = 29.9900m,
                Priority = 5,
                Ram = 6,
                Cores = 2,
                Storage = 48,
                BackupStorage = 96,
            },
            new VirtualMachine
            {
                Id = Guid.Parse("38B80CFB-D4B1-4AF7-8C71-90419AEE597D"),
                Name = "8 GB Server",
                SubscriptionId = Guid.Parse("0AD313A7-5F82-11EB-9134-195562EA7073"),
                ImageUrl = "assets/images/temp/box1.png",
                PricePerUnit = 39.9900m,
                Priority = 6,
                Ram = 8,
                Cores = 2,
                Storage = 64,
                BackupStorage = 128,
            },
        });

        context.ShoppingCarts.AddRange(new[]
        {
            new ShoppingCart
            {
                Id = Guid.Parse("7c3f6dd5-ede4-4f99-8125-62d10f56d9bb"),
                UserId = Guid.Parse("fa9d9665-564e-4561-aa00-70f7523d6df8"),
                Created = DateTime.UtcNow,
                Items = new List<Item>
                {
                    new Item
                    {
                        Id = Guid.NewGuid(),
                        ProductId = Guid.Parse("B4B4FE82-5F81-11EB-9134-195562EA7073"),
                        Quantity = 1,
                        BackupStorage = 0,
                        Created = DateTime.UtcNow,
                        Discount = 0,
                        Priority = 1,
                        Ram = 0,
                        RelatedProductId = null,
                        Storage = 0,
                        Type = ProductTypes.Subscription,
                        UnitPrice = 4.99m,

                    }
                }
            }
        });

        context.SaveChanges();
    }
}
