using System.Globalization;

namespace Sportwow.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string ImageUrl { get; set; } = "";
    public int Stock { get; set; }
    public string Description { get; set; } = "";
    public string Specifications { get; set; } = "";
    public int UnitsSold { get; set; }
    public bool IsHidden { get; set; }
    public bool IsRemoved { get; set; }      // kept so old data stays valid

    // Prices and discount
    public decimal BasePrice { get; set; }
    public decimal? SalePrice { get; set; }
    public DateTime? SaleStart { get; set; }
    public DateTime? SaleEnd { get; set; }

    // Calculated: the discount works only between the two dates
    public bool IsOnSale => SalePrice < BasePrice && SaleStart <= DateTime.Today && SaleEnd >= DateTime.Today;
    public decimal Price => IsOnSale ? SalePrice!.Value : BasePrice;
    public decimal? OldPrice => IsOnSale ? BasePrice : null;
    public string? DiscountEnds => IsOnSale ? SaleEnd!.Value.ToString("MMM d", CultureInfo.InvariantCulture) : null;
}
