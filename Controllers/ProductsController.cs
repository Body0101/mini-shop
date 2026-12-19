using GdgBackendShop.Models;
using Microsoft.AspNetCore.Mvc;

namespace GdgBackendShop.Controllers;

public class ProductsController : Controller
{
    private static readonly IReadOnlyList<Product> Products =
    [
        new() { Id = 1, Name = "Wireless Mouse", Price = 10.99m, Category = "Electronics", Description = "A comfortable wireless mouse with precise tracking for everyday work." },
        new() { Id = 2, Name = "Laptop Backpack", Price = 19.99m, Category = "Accessories", Description = "A lightweight backpack with a padded laptop sleeve and room for daily essentials." },
        new() { Id = 3, Name = "USB-C Cable", Price = 5.99m, Category = "Electronics", Description = "A durable USB-C cable for charging and syncing compatible devices." },
        new() { Id = 4, Name = "Developer Notebook", Price = 15.49m, Category = "Stationery", Description = "A lay-flat notebook for planning projects, sketching ideas, and writing code notes." }
    ];

    public IActionResult Index(string? search, string? category)
    {
        var filteredProducts = Products.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            filteredProducts = filteredProducts.Where(product =>
                product.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                product.Description.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                product.Category.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(category))
            filteredProducts = filteredProducts.Where(product => product.Category.Equals(category, StringComparison.OrdinalIgnoreCase));

        ViewData["Search"] = search;
        ViewData["Category"] = category;
        ViewData["Categories"] = Products.Select(product => product.Category).Distinct().OrderBy(name => name).ToList();
        return View(filteredProducts.ToList());
    }

    public IActionResult Details(int id)
    {
        var product = Products.FirstOrDefault(product => product.Id == id);
        return product is null ? NotFound() : View(product);
    }
}
