namespace Sportwow.Models;

public class CheckoutViewModel
{
    public string CheckoutId { get; set; } = "";
    public int? BuyNow { get; set; }                  // product id when "Buy now" was used
    public List<CartLine> Lines { get; set; } = new();
    public decimal Total => Lines.Sum(l => l.Total);
}