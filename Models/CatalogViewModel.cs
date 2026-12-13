namespace Sportwow.Models;

// Replaces the useState variables of CatalogPage.tsx. Filled from the URL (GET).
public class CatalogFilter
{
    public string? Query { get; set; }
    public string Category { get; set; } = "All";
    public string? Tab { get; set; }        // the category button that was clicked
    public int? MaxPrice { get; set; }         // empty = no limit
    public bool InStock { get; set; }
    public bool OnSale { get; set; }
    public string Sort { get; set; } = "popular";
}

// Everything the home page View needs
public class CatalogViewModel
{
    public CatalogFilter Filter { get; set; } = new();
    public List<Product> Products { get; set; } = new();   // after filtering
    public List<Product> AllVisible { get; set; } = new(); // for the counters
}
