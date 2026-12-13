using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Sportwow.Data;
using Sportwow.Models;

namespace Sportwow.Controllers;

public class HomeController : Controller
{
    public IActionResult Index(CatalogFilter filter)
    {
        filter.Category = filter.Tab ?? filter.Category;

        var all = StoreData.Products.Where(p => !p.IsHidden).ToList();
        IEnumerable<Product> result = all;

        if (filter.Category != "All")
            result = result.Where(p => p.Category == filter.Category);

        if (!string.IsNullOrWhiteSpace(filter.Query))
        {
            var text = filter.Query.Trim();
            result = result.Where(p =>
                p.Name.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                p.Category.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                p.Specifications.Contains(text, StringComparison.OrdinalIgnoreCase));
        }

        if (filter.MaxPrice != null)
            result = result.Where(p => p.Price <= filter.MaxPrice);

        if (filter.InStock) result = result.Where(p => p.Stock > 0);
        if (filter.OnSale) result = result.Where(p => p.OldPrice != null);

        result = filter.Sort switch
        {
            "low" => result.OrderBy(p => p.Price),
            "high" => result.OrderByDescending(p => p.Price),
            _ => result.OrderByDescending(p => p.UnitsSold)
        };

        return View(new CatalogViewModel
        {
            Filter = filter,
            Products = result.ToList(),
            AllVisible = all
        });
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
