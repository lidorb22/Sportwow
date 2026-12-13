using Microsoft.AspNetCore.Mvc;
using Sportwow.Data;

namespace Sportwow.ViewComponents;

public class CartViewComponent : ViewComponent
{
    public IViewComponentResult Invoke() => View(CartSession.GetLines(HttpContext.Session));
}