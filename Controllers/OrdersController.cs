using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sportwow.Data;

namespace Sportwow.Controllers;

[Authorize(Roles = "Customer")]
public class OrdersController : Controller
{
    private string Email => User.FindFirstValue(ClaimTypes.Email)!;

    public IActionResult Index() => View(OrderStore.ForCustomer(Email));

    public IActionResult Details(string id)
    {
        var order = OrderStore.Find(id);
        if (order == null) return NotFound();
        if (order.CustomerEmail != Email) return Forbid();   // someone else's order
        return View(order);
    }
}