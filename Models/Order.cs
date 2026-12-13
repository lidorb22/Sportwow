namespace Sportwow.Models;

public class Order
{
    public string Id { get; set; } = "";
    public string CheckoutId { get; set; } = "";   // stops the same payment creating two orders
    public string CustomerEmail { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public string Status { get; set; } = "Pending";
    public List<OrderLine> Lines { get; set; } = new();
    public decimal Total => Lines.Sum(l => l.Total);
    public int Items => Lines.Sum(l => l.Quantity);
}

// A copy of the product at the moment of purchase, so old orders never change
public class OrderLine
{
    public int ProductId { get; set; }
    public string Name { get; set; } = "";
    public string ImageUrl { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal Total => UnitPrice * Quantity;
}