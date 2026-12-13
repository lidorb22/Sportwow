using Microsoft.AspNetCore.Mvc;
using Sportwow.Data;

namespace Sportwow.Controllers;

public class ProductsController : Controller
{
    // GET /Products/Details/5
    public IActionResult Details(int id)
    {
        var product = StoreData.Products.FirstOrDefault(p => p.Id == id && !p.IsHidden);

        if (product == null)
            return NotFound();   // status code 404

        return View(product);
    }
}