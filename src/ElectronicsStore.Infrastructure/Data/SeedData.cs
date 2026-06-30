using ElectronicsStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ElectronicsStore.Infrastructure.Data;

public static class SeedData
{
    private static readonly DateTime SeedDate = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public static void Seed(this ModelBuilder modelBuilder)
    {
        SeedCustomers(modelBuilder);
        SeedProducts(modelBuilder);
        SeedOrders(modelBuilder);
    }

    private static void SeedCustomers(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = 1, Name = "Thabo Mokoena", Email = "thabo@example.com", CreatedAt = SeedDate },
            new Customer { Id = 2, Name = "Nomsa Dlamini", Email = "nomsa@example.com", CreatedAt = SeedDate },
            new Customer { Id = 3, Name = "James van der Berg", Email = "james@example.com", CreatedAt = SeedDate },
            new Customer { Id = 4, Name = "Lerato Khumalo", Email = "lerato@example.com", CreatedAt = SeedDate },
            new Customer { Id = 5, Name = "Sipho Nkosi", Email = "sipho@example.com", CreatedAt = SeedDate });
    }

    private static void SeedProducts(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Samsung 55\" 4K TV", Description = "Smart LED television", Sku = "TV-SAM-55", UnitPrice = 12999.00m },
            new Product { Id = 2, Name = "Sony Alpha Camera", Description = "Mirrorless digital camera", Sku = "CAM-SNY-A7", UnitPrice = 24999.00m },
            new Product { Id = 3, Name = "JBL Portable Radio", Description = "Bluetooth portable radio", Sku = "RAD-JBL-01", UnitPrice = 1499.00m },
            new Product { Id = 4, Name = "LG Soundbar", Description = "2.1 channel soundbar", Sku = "AUD-LG-SB", UnitPrice = 3999.00m },
            new Product { Id = 5, Name = "Canon DSLR Camera", Description = "Entry-level DSLR", Sku = "CAM-CAN-DS", UnitPrice = 8999.00m },
            new Product { Id = 6, Name = "Hisense 32\" TV", Description = "Compact HD TV", Sku = "TV-HIS-32", UnitPrice = 3499.00m },
            new Product { Id = 7, Name = "Panasonic Radio", Description = "AM/FM tabletop radio", Sku = "RAD-PAN-02", UnitPrice = 899.00m },
            new Product { Id = 8, Name = "GoPro Action Camera", Description = "Waterproof action cam", Sku = "CAM-GOP-11", UnitPrice = 5999.00m },
            new Product { Id = 9, Name = "Philips Bluetooth Speaker", Description = "Portable speaker", Sku = "AUD-PHI-BT", UnitPrice = 1299.00m },
            new Product { Id = 10, Name = "TCL 65\" QLED TV", Description = "Premium QLED display", Sku = "TV-TCL-65", UnitPrice = 18999.00m },
            new Product { Id = 11, Name = "Nikon Mirrorless Camera", Description = "Full-frame mirrorless", Sku = "CAM-NIK-Z", UnitPrice = 32999.00m },
            new Product { Id = 12, Name = "Bose Headphones", Description = "Noise-cancelling headphones", Sku = "AUD-BOS-NC", UnitPrice = 4999.00m });
    }

    private static void SeedOrders(ModelBuilder modelBuilder)
    {
        var orders = new[]
        {
            new { OrderId = 1, CustomerId = 1, OrderDate = new DateTime(2026, 4, 3, 10, 0, 0, DateTimeKind.Utc), ProductId = 1, Qty = 15 },
            new { OrderId = 2, CustomerId = 2, OrderDate = new DateTime(2026, 4, 5, 11, 0, 0, DateTimeKind.Utc), ProductId = 1, Qty = 8 },
            new { OrderId = 3, CustomerId = 3, OrderDate = new DateTime(2026, 4, 8, 9, 0, 0, DateTimeKind.Utc), ProductId = 3, Qty = 25 },
            new { OrderId = 4, CustomerId = 1, OrderDate = new DateTime(2026, 4, 12, 14, 0, 0, DateTimeKind.Utc), ProductId = 6, Qty = 12 },
            new { OrderId = 5, CustomerId = 4, OrderDate = new DateTime(2026, 4, 15, 16, 0, 0, DateTimeKind.Utc), ProductId = 2, Qty = 3 },
            new { OrderId = 6, CustomerId = 5, OrderDate = new DateTime(2026, 4, 20, 8, 0, 0, DateTimeKind.Utc), ProductId = 3, Qty = 30 },
            new { OrderId = 7, CustomerId = 2, OrderDate = new DateTime(2026, 4, 22, 13, 0, 0, DateTimeKind.Utc), ProductId = 7, Qty = 18 },
            new { OrderId = 8, CustomerId = 3, OrderDate = new DateTime(2026, 4, 28, 10, 0, 0, DateTimeKind.Utc), ProductId = 1, Qty = 5 },

            new { OrderId = 9, CustomerId = 1, OrderDate = new DateTime(2026, 5, 2, 9, 0, 0, DateTimeKind.Utc), ProductId = 10, Qty = 6 },
            new { OrderId = 10, CustomerId = 2, OrderDate = new DateTime(2026, 5, 6, 11, 0, 0, DateTimeKind.Utc), ProductId = 3, Qty = 40 },
            new { OrderId = 11, CustomerId = 3, OrderDate = new DateTime(2026, 5, 10, 15, 0, 0, DateTimeKind.Utc), ProductId = 8, Qty = 22 },
            new { OrderId = 12, CustomerId = 4, OrderDate = new DateTime(2026, 5, 14, 8, 0, 0, DateTimeKind.Utc), ProductId = 1, Qty = 20 },
            new { OrderId = 13, CustomerId = 5, OrderDate = new DateTime(2026, 5, 18, 12, 0, 0, DateTimeKind.Utc), ProductId = 6, Qty = 15 },
            new { OrderId = 14, CustomerId = 1, OrderDate = new DateTime(2026, 5, 22, 10, 0, 0, DateTimeKind.Utc), ProductId = 9, Qty = 50 },
            new { OrderId = 15, CustomerId = 2, OrderDate = new DateTime(2026, 5, 25, 14, 0, 0, DateTimeKind.Utc), ProductId = 4, Qty = 7 },
            new { OrderId = 16, CustomerId = 3, OrderDate = new DateTime(2026, 5, 30, 9, 0, 0, DateTimeKind.Utc), ProductId = 3, Qty = 12 },

            new { OrderId = 17, CustomerId = 4, OrderDate = new DateTime(2026, 6, 1, 10, 0, 0, DateTimeKind.Utc), ProductId = 1, Qty = 25 },
            new { OrderId = 18, CustomerId = 5, OrderDate = new DateTime(2026, 6, 5, 11, 0, 0, DateTimeKind.Utc), ProductId = 3, Qty = 35 },
            new { OrderId = 19, CustomerId = 1, OrderDate = new DateTime(2026, 6, 8, 9, 0, 0, DateTimeKind.Utc), ProductId = 12, Qty = 10 },
            new { OrderId = 20, CustomerId = 2, OrderDate = new DateTime(2026, 6, 12, 13, 0, 0, DateTimeKind.Utc), ProductId = 6, Qty = 28 },
            new { OrderId = 21, CustomerId = 3, OrderDate = new DateTime(2026, 6, 15, 8, 0, 0, DateTimeKind.Utc), ProductId = 8, Qty = 14 },
            new { OrderId = 22, CustomerId = 4, OrderDate = new DateTime(2026, 6, 18, 16, 0, 0, DateTimeKind.Utc), ProductId = 10, Qty = 4 },
            new { OrderId = 23, CustomerId = 5, OrderDate = new DateTime(2026, 6, 22, 10, 0, 0, DateTimeKind.Utc), ProductId = 1, Qty = 10 },
            new { OrderId = 24, CustomerId = 1, OrderDate = new DateTime(2026, 6, 25, 14, 0, 0, DateTimeKind.Utc), ProductId = 9, Qty = 45 },
            new { OrderId = 25, CustomerId = 2, OrderDate = new DateTime(2026, 6, 28, 9, 0, 0, DateTimeKind.Utc), ProductId = 3, Qty = 20 }
        };

        var productPrices = new Dictionary<int, decimal>
        {
            [1] = 12999.00m, [2] = 24999.00m, [3] = 1499.00m, [4] = 3999.00m,
            [5] = 8999.00m, [6] = 3499.00m, [7] = 899.00m, [8] = 5999.00m,
            [9] = 1299.00m, [10] = 18999.00m, [11] = 32999.00m, [12] = 4999.00m
        };

        var orderEntities = orders.Select(o => new Order
        {
            Id = o.OrderId,
            CustomerId = o.CustomerId,
            OrderDate = o.OrderDate
        }).ToArray();

        modelBuilder.Entity<Order>().HasData(orderEntities);

        var lineId = 1;
        foreach (var o in orders)
        {
            modelBuilder.Entity<OrderLine>().HasData(new OrderLine
            {
                Id = lineId++,
                OrderId = o.OrderId,
                ProductId = o.ProductId,
                Quantity = o.Qty,
                UnitPrice = productPrices[o.ProductId]
            });
        }
    }
}
