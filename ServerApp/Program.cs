using Microsoft.Extensions.Caching.Memory;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMemoryCache();
builder.Services.AddCors();
var app = builder.Build();

app.UseCors(policy =>
    policy.AllowAnyOrigin()
          .AllowAnyMethod()
          .AllowAnyHeader());

app.MapGet("/api/productlist", (IMemoryCache cache) =>
{
    const string cacheKey = "productList";

    if (!cache.TryGetValue(cacheKey, out object? products))
    {
        products = new[]
        {
            new
            {
                Id = 1,
                Name = "Laptop",
                Price = 1200.50,
                Stock = 25,
                Category = new
                {
                    Id = 101,
                    Name = "Electronics"
                }
            },
            new
            {
                Id = 2,
                Name = "Headphones",
                Price = 50.00,
                Stock = 100,
                Category = new
                {
                    Id = 102,
                    Name = "Accessories"
                }
            },
            new
            {
                Id = 3,
                Name = "Keyboard",
                Price = 75.99,
                Stock = 40,
                Category = new
                {
                    Id = 103,
                    Name = "Computer Accessories"
                }
            }
        };

        cache.Set(cacheKey, products, TimeSpan.FromMinutes(10));
    }

    return Results.Ok(products);
});

app.Run();
