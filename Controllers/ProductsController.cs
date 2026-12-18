using Microsoft.AspNetCore.Mvc;
using MvcDemo.Models;

namespace MvcDemo.Controllers;

public class ProductsController : Controller
{
    private static List<Product> GetProducts()
    {
        return new List<Product>
        {
            new Product { Id = 1,
                Name = "Wireless Mouse",
                Price = 49.90m, Stock = 12 },
            new Product { Id = 2,
                Name = "USB Keyboard",
                Price = 79.00m, Stock = 5 },
            new Product { Id = 3,
                Name = "Laptop Stand",
                Price = 59.50m, Stock = 0 }
        };
    }

    public IActionResult Index()
    {
        return View(GetProducts());
    }

    public IActionResult Details(int id)
    {
        var product = GetProducts()
            .FirstOrDefault(p => p.Id == id);

        if (product is null)
        {
            return NotFound();
        }
        return View(product);
    }
}
