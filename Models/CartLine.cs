namespace Sportwow.Models;

// One row in the cart (replaces the CartItem type in Drawers.tsx)
public class CartLine
{
    public Product Product { get; set; } = new();
    public int Quantity { get; set; }
    public decimal Total => Product.Price * Quantity;
}
