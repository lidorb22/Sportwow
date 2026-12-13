using System.ComponentModel.DataAnnotations;

namespace Sportwow.Models;

public class ProductInput
{
    public int Id { get; set; }              // 0 = new product

    [Required(ErrorMessage = "Enter a product name."), StringLength(80)]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Enter a description.")]
    public string Description { get; set; } = "";

    [Required(ErrorMessage = "Enter an image address."), Url(ErrorMessage = "Enter a full image URL (https://...).")]
    public string ImageUrl { get; set; } = "";

    [Required(ErrorMessage = "Choose a category.")]
    public string Category { get; set; } = "";

    [Range(0.01, 100000, ErrorMessage = "The price must be above 0.")]
    public decimal Price { get; set; }

    [Range(0, 100000, ErrorMessage = "Stock cannot be negative.")]
    public int Stock { get; set; }

    [Required(ErrorMessage = "Enter specifications, for example: Size: 5; Weight: 430 g")]
    public string Specifications { get; set; } = "";
}

public class DiscountInput
{
    public int ProductId { get; set; }

    [Range(1, 90, ErrorMessage = "The discount must be between 1% and 90%.")]
    public int Percent { get; set; } = 20;

    [DataType(DataType.Date)]
    public DateTime Start { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    public DateTime End { get; set; } = DateTime.Today.AddDays(6);
}

public class CustomerRow
{
    public User Customer { get; set; } = new();
    public List<Order> Orders { get; set; } = new();
}
