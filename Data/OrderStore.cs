using Sportwow.Models;

namespace Sportwow.Data;

// Temporary orders in memory. Later: database tables + a transaction.
public static class OrderStore
{
    private static readonly object Gate = new();
    private static readonly List<Order> Orders = new();

    static OrderStore()
    {
        // One demo order for the demo customer
        var order = new Order
        {
            Id = "SW-10001", CheckoutId = "demo", CustomerEmail = "customer@sportwow.test",
            CreatedAt = DateTime.Now.AddDays(-5), Status = "Shipped"
        };
        order.Lines.Add(ToLine(StoreData.Products.First(p => p.Id == 15), 1));
        order.Lines.Add(ToLine(StoreData.Products.First(p => p.Id == 16), 4));
        Orders.Add(order);
    }

    public static Order? Find(string id) { lock (Gate) return Orders.FirstOrDefault(o => o.Id == id); }

    public static Order? FindByCheckout(string checkoutId) { lock (Gate) return Orders.FirstOrDefault(o => o.CheckoutId == checkoutId); }

    public static List<Order> ForCustomer(string email)
    {
        lock (Gate)
            return Orders.Where(o => o.CustomerEmail.Equals(email, StringComparison.OrdinalIgnoreCase))
                         .OrderByDescending(o => o.CreatedAt).ToList();
    }

    public static List<Order> All() { lock (Gate) return Orders.OrderByDescending(o => o.CreatedAt).ToList(); }

    public static bool SetStatus(string id, string status)
    {
        lock (Gate)
        {
            var order = Orders.FirstOrDefault(o => o.Id == id);
            if (order == null || !Statuses.Contains(status)) return false;
            order.Status = status;
            return true;
        }
    }

    public static readonly string[] Statuses = { "Pending", "Processing", "Shipped", "Delivered" };

    // "lock" lets only one customer at a time check and reduce the stock,
    // so two people cannot both buy the last unit.
    public static Order? Place(string email, string checkoutId, Dictionary<int, int> items, out string error)
    {
        lock (Gate)
        {
            error = "";
            var existing = Orders.FirstOrDefault(o => o.CheckoutId == checkoutId && o.CustomerEmail == email);
            if (existing != null) return existing;

            if (items.Count == 0) { error = "Your cart is empty."; return null; }

            var order = new Order { CheckoutId = checkoutId, CustomerEmail = email, CreatedAt = DateTime.Now };

            // 1. check everything first
            foreach (var (id, quantity) in items)
            {
                var product = StoreData.Products.FirstOrDefault(p => p.Id == id && !p.IsHidden);
                if (product == null) { error = "An item in your cart is no longer available."; return null; }
                if (quantity < 1 || quantity > product.Stock)
                {
                    error = $"Only {product.Stock} units of {product.Name} are in stock.";
                    return null;
                }
                order.Lines.Add(ToLine(product, quantity));   // current price from the server
            }

            // 2. only then change the stock
            foreach (var line in order.Lines)
            {
                var product = StoreData.Products.First(p => p.Id == line.ProductId);
                product.Stock -= line.Quantity;
                product.UnitsSold += line.Quantity;
            }

            order.Id = $"SW-{10001 + Orders.Count}";
            Orders.Add(order);
            return order;
        }
    }

    private static OrderLine ToLine(Product p, int quantity) => new()
    {
        ProductId = p.Id, Name = p.Name, ImageUrl = p.ImageUrl, UnitPrice = p.Price, Quantity = quantity
    };
}
