using EFCoreWebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCoreWebAPI.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext context)
    {
        // Apply pending migrations automatically
        await context.Database.MigrateAsync();

        // If data already exists, do nothing
        if (await context.Products.AnyAsync())
            return;

        var products = new List<Product>
        {
            new Product { Name = "MacBook Pro", Price = 2500 },
            new Product { Name = "iPhone 15", Price = 1200 },
            new Product { Name = "AirPods Pro", Price = 300 }
        };

        await context.Products.AddRangeAsync(products);
        await context.SaveChangesAsync();
    }
}
