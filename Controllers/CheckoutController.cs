using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportwow.Data;
using Sportwow.Models;

namespace Sportwow.Controllers;

[Authorize(Roles = "Customer")]   // guests are sent to Login, admins to AccessDenied
public class CheckoutController : Controller
{
    private string Email => User.FindFirstValue(ClaimTypes.Email)!;

    [HttpGet]
    public IActionResult Index(int? buyNow)
    {
        var lines = CartSession.GetLines(HttpContext.Session);

        if (buyNow != null)
        {
            var product = StoreData.Products.FirstOrDefault(p => p.Id == buyNow && !p.IsHidden);
            if (product == null) return NotFound();
            lines = new() { new CartLine { Product = product, Quantity = 1 } };
        }

        return View(new CheckoutViewModel
        {
            CheckoutId = Guid.NewGuid().ToString("N"),
            BuyNow = buyNow,
            Lines = lines
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Confirm(string checkoutId, int? buyNow, string simulate)
    {
        if (string.IsNullOrWhiteSpace(checkoutId) || (simulate != "success" && simulate != "failure"))
            return BadRequest();

        // Double click or refresh: show the order that already exists
        var existing = OrderStore.FindByCheckout(checkoutId);
        if (existing != null && existing.CustomerEmail == Email)
            return RedirectToAction(nameof(Success), new { id = existing.Id });

        // Simulated failed payment: no order, stock unchanged
        if (simulate == "failure")
            return RedirectToAction(nameof(Failure), new { buyNow });

        var items = buyNow != null
            ? new Dictionary<int, int> { [buyNow.Value] = 1 }
            : CartSession.Read(HttpContext.Session);

        var order = OrderStore.Place(Email, checkoutId, items, out var error);
        if (order == null)
        {
            TempData["CheckoutError"] = error;
            return RedirectToAction(nameof(Index), new { buyNow });
        }

        if (buyNow == null)
            CartSession.Save(HttpContext.Session, new());

        return RedirectToAction(nameof(Success), new { id = order.Id });
    }

    public IActionResult Success(string id)
    {
        var order = OrderStore.Find(id);
        if (order == null) return NotFound();
        if (order.CustomerEmail != Email) return Forbid();
        return View(order);
    }

    public IActionResult Failure(int? buyNow) => View(buyNow);
}