using Microsoft.AspNetCore.Mvc;
using Sportwow.Data;

namespace Sportwow.Controllers;

public class CartController : Controller
{
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Add(int productId, string? returnUrl)
    {
        var current = CartSession.Read(HttpContext.Session).GetValueOrDefault(productId);
        return SetQuantity(productId, current + 1, returnUrl);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Update(int productId, int quantity, string? returnUrl) =>
        SetQuantity(productId, quantity, returnUrl);

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Remove(int productId, string? returnUrl) =>
        SetQuantity(productId, 0, returnUrl);

    private IActionResult SetQuantity(int productId, int quantity, string? returnUrl)
    {
        var cart = CartSession.Read(HttpContext.Session);
        var product = StoreData.Products.FirstOrDefault(p => p.Id == productId && !p.IsHidden);

        if (quantity < 1)
            cart.Remove(productId);
        else if (product == null || product.Stock == 0)
            TempData["CartError"] = "This product is not available.";
        else if (quantity > product.Stock)
            TempData["CartError"] = $"Only {product.Stock} units of {product.Name} are in stock.";
        else
            cart[productId] = quantity;

        CartSession.Save(HttpContext.Session, cart);
        TempData["OpenCart"] = true;

        // Go back to the page we came from (local addresses only)
        return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl! : "/");
    }
}