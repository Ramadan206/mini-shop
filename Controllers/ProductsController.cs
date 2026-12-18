using Microsoft.AspNetCore.Mvc;
using Shop.Models;

namespace Shop.Controllers;

public class ProductsController : Controller
{
    private static List<Product> products = new()
    {
        new Product { Id = 1, Name = "MacBook Pro", Price = 1299.99m, Category = "Laptops", Description = "Powerful laptop for work and creative tasks." },
        new Product { Id = 2, Name = "Wireless Mouse", Price = 29.99m, Category = "Accessories", Description = "Comfortable mouse with long battery life." },
        new Product { Id = 3, Name = "Mechanical Keyboard", Price = 79.99m, Category = "Accessories", Description = "Keyboard with tactile switches for fast typing." },
        new Product { Id = 4, Name = "4K Monitor", Price = 349.99m, Category = "Monitors", Description = "Sharp 4K display with vivid colors." },
        new Product { Id = 5, Name = "Wireless Headphones", Price = 119.99m, Category = "Audio", Description = "Clear sound with noise cancellation." }
    };

    public IActionResult Index(string? search, string? category)
    {
        var result = products;

        if (!string.IsNullOrWhiteSpace(search))
        {
            result = result
                .Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            result = result
                .Where(p => p.Category == category)
                .ToList();
        }

        return View(result);
    }

    public IActionResult Details(int id)
    {
        var product = products.FirstOrDefault(p => p.Id == id);
        if (product == null) return NotFound();
        return View(product);
    }
}