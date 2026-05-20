using Microsoft.EntityFrameworkCore;
using Products.Domain.Entities;
using Products.Infrastructure.Persistence;

namespace Products.Api.Data;

public static class SeedData
{
    public static async Task InitializeAsync(ProductsDbContext context)
    {
        if (await context.Products.AnyAsync())
        {
            return;
        }

        var products = new[]
        {
            Product.Create("Wireless Headphones", "High-quality wireless headphones with noise cancellation", 149.99m, "Black", 50),
            Product.Create("Smart Watch", "Fitness tracking smart watch with heart rate monitor", 249.99m, "Silver", 30),
            Product.Create("Running Shoes", "Lightweight running shoes for athletes", 89.99m, "Blue", 100),
            Product.Create("Coffee Maker", "Automatic drip coffee maker with timer", 79.99m, "Red", 25),
            Product.Create("Yoga Mat", "Eco-friendly non-slip yoga mat", 29.99m, "Purple", 75),
            Product.Create("Backpack", "Water-resistant laptop backpack", 59.99m, "Green", 60),
            Product.Create("Desk Lamp", "LED desk lamp with adjustable brightness", 45.99m, "White", 40),
            Product.Create("Bluetooth Speaker", "Portable waterproof speaker", 69.99m, "Black", 55),
        };

        await context.Products.AddRangeAsync(products);
        await context.SaveChangesAsync();
    }
}