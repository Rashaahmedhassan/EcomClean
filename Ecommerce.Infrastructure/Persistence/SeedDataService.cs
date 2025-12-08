using Ecommerce.Domain.Entities;
using Ecommerce.Infrastructure.Persistence.Data;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Ecommerce.Infrastructure.Persistence
{
    public class SeedDataService
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            if (!context.Brands.Any())
            {
                var brands = ReadJson<List<Brand>>("Brand.json");
                context.Brands.AddRange(brands);

            }

            if (!context.Categories.Any())
            {
                var categories = ReadJson<List<Category>>("Category.json");
                context.Categories.AddRange(categories);
            }

            if (!context.Products.Any())
            {
                var products = ReadJson<List<Product>>("Product.json");
                context.Products.AddRange(products);
            }
            await context.SaveChangesAsync();
        }



        private static T ReadJson<T>(string fileName)
        {
            var assembly = typeof(SeedDataService).Assembly;
            var resourceName = assembly
                .GetManifestResourceNames()
                .FirstOrDefault(x => x.EndsWith(fileName));

            if (resourceName == null)
                throw new Exception($"Embedded resource not found: {fileName}");

            using var stream = assembly.GetManifestResourceStream(resourceName);
            using var reader = new StreamReader(stream);
            var json = reader.ReadToEnd();

            return JsonSerializer.Deserialize<T>(json);
        }
    }
    
}