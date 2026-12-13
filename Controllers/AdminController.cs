using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportwow.Data;
using Sportwow.Models;

namespace Sportwow.Controllers;

[Authorize(Roles = "Admin")]   // everyone else is blocked by the server
[AutoValidateAntiforgeryToken]
public class AdminController : Controller
{
    private static List<Product> Active() => StoreData.Products.Where(p => !p.IsRemoved).ToList();
    private static Product? Find(int id) => StoreData.Products.FirstOrDefault(p => p.Id == id && !p.IsRemoved);

    public IActionResult Index() => View();

    // ---------- Products ----------
    public IActionResult Products(string? query)
    {
        var list = Active();
        if (!string.IsNullOrWhiteSpace(query))
            list = list.Where(p => p.Name.Contains(query.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
        ViewBag.Query = query;
        return View(list);
    }

    [HttpGet]
    public IActionResult ProductForm(int? id)
    {
        ViewBag.Categories = StoreData.Categories;
        if (id == null) return View(new ProductInput());

        var p = Find(id.Value);
        if (p == null) return NotFound();

        return View(new ProductInput
        {
            Id = p.Id, Name = p.Name, Description = p.Description, ImageUrl = p.ImageUrl,
            Category = p.Category, Price = p.BasePrice, Stock = p.Stock, Specifications = p.Specifications
        });
    }

    [HttpPost]
    public IActionResult ProductForm(ProductInput input)
    {
        if (!StoreData.Categories.Contains(input.Category))
            ModelState.AddModelError(nameof(input.Category), "Choose an existing category.");

        if (!ModelState.IsValid)
        {
            ViewBag.Categories = StoreData.Categories;
            return View(input);
        }

        var product = input.Id == 0 ? new Product() : Find(input.Id);
        if (product == null) return NotFound();

        product.Name = input.Name;
        product.Description = input.Description;
        product.ImageUrl = input.ImageUrl;
        product.Category = input.Category;
        product.BasePrice = input.Price;
        product.Stock = input.Stock;
        product.Specifications = input.Specifications;

        if (input.Id == 0)
        {
            product.Id = StoreData.Products.Max(p => p.Id) + 1;
            StoreData.Products.Add(product);
        }

        TempData["Message"] = "Product saved.";
        return RedirectToAction(nameof(Products));
    }

    [HttpPost]
    public IActionResult ToggleHidden(int id)
    {
        var p = Find(id);
        if (p == null) return NotFound();
        p.IsHidden = !p.IsHidden;
        return RedirectToAction(nameof(Products));
    }

    [HttpPost]
    public IActionResult Remove(int id)
    {
        var p = Find(id);
        if (p == null) return NotFound();
        p.IsRemoved = true;
        p.IsHidden = true;       // leaves the catalog and the AI; old orders stay
        TempData["Message"] = $"{p.Name} was removed.";
        return RedirectToAction(nameof(Products));
    }

    [HttpPost]
    public IActionResult Restock(int id, int amount)
    {
        var p = Find(id);
        if (p == null) return NotFound();

        if (amount < 1 || amount > 10000)
            TempData["Error"] = "Enter an amount between 1 and 10,000.";
        else
        {
            p.Stock += amount;
            TempData["Message"] = $"Added {amount} units to {p.Name}.";
        }
        return RedirectToAction(nameof(Products));
    }

    // ---------- Categories ----------
    public IActionResult Categories() => View(StoreData.Categories);

    [HttpPost]
    public IActionResult AddCategory(string? name)
    {
        name = name?.Trim();
        if (string.IsNullOrEmpty(name) || name.Length > 30 || name == "All")
            TempData["Error"] = "Enter a category name (up to 30 characters).";
        else if (StoreData.Categories.Contains(name, StringComparer.OrdinalIgnoreCase))
            TempData["Error"] = "This category already exists.";
        else
            StoreData.Categories.Add(name);
        return RedirectToAction(nameof(Categories));
    }

    [HttpPost]
    public IActionResult DeleteCategory(string name)
    {
        if (Active().Any(p => p.Category == name))
            TempData["Error"] = "You cannot delete a category that has products.";
        else if (StoreData.Categories.Count <= 4)
            TempData["Error"] = "The store needs at least four categories.";
        else
            StoreData.Categories.Remove(name);
        return RedirectToAction(nameof(Categories));
    }

    // ---------- Discounts ----------
    [HttpGet]
    public IActionResult Discounts()
    {
        ViewBag.Products = Active();
        return View(new DiscountInput());
    }

    [HttpPost]
    public IActionResult Discounts(DiscountInput input)
    {
        var product = Find(input.ProductId);
        var days = (input.End.Date - input.Start.Date).Days + 1;   // both days included

        if (product == null)
            ModelState.AddModelError(nameof(input.ProductId), "Choose a product.");
        if (input.End.Date < input.Start.Date)
            ModelState.AddModelError(nameof(input.End), "The end date is before the start date.");
        else if (days > 7)
            ModelState.AddModelError(nameof(input.End), "A discount can last 7 days at most.");
        else if (input.End.Date < DateTime.Today)
            ModelState.AddModelError(nameof(input.End), "The end date has already passed.");

        if (!ModelState.IsValid)
        {
            ViewBag.Products = Active();
            return View(input);
        }

        product!.SalePrice = Math.Round(product.BasePrice * (100 - input.Percent) / 100, 2);
        product.SaleStart = input.Start.Date;
        product.SaleEnd = input.End.Date;
        TempData["Message"] = $"Discount saved for {product.Name}.";
        return RedirectToAction(nameof(Discounts));
    }

    [HttpPost]
    public IActionResult EndDiscount(int id)
    {
        var p = Find(id);
        if (p == null) return NotFound();
        p.SalePrice = null;
        p.SaleStart = null;
        p.SaleEnd = null;
        return RedirectToAction(nameof(Discounts));
    }

    // ---------- Customers and orders ----------
    public IActionResult Customers() =>
        View(UserStore.Customers()
            .Select(c => new CustomerRow { Customer = c, Orders = OrderStore.ForCustomer(c.Email) })
            .ToList());

    public IActionResult Orders() => View(OrderStore.All());

    [HttpPost]
    public IActionResult UpdateStatus(string id, string status)
    {
        if (!OrderStore.SetStatus(id, status)) return BadRequest();
        TempData["Message"] = $"Order {id} is now {status}.";
        return RedirectToAction(nameof(Orders));
    }
}
