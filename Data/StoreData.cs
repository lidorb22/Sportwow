using Sportwow.Models;

namespace Sportwow.Data;

// Temporary mock data. Later this is replaced by a database (Entity Framework Core).
public static class StoreData
{
    private static class Photos
    {
        public const string Football = "https://images.unsplash.com/photo-1579952363873-27f3bade9f55?auto=format&fit=crop&w=900&q=85";
        public const string Boots = "https://images.unsplash.com/photo-1511886929837-354d827aae26?auto=format&fit=crop&w=900&q=85";
        public const string Field = "https://images.unsplash.com/photo-1431324155629-1a6deb1dec8d?auto=format&fit=crop&w=900&q=85";
        public const string Basketball = "https://images.unsplash.com/photo-1546519638-68e109498ffc?auto=format&fit=crop&w=900&q=85";
        public const string Basketball2 = "https://images.unsplash.com/photo-1519861531473-9200262188bf?auto=format&fit=crop&w=900&q=85";
        public const string Tennis = "https://images.unsplash.com/photo-1595435934249-5df7ed86e1c0?auto=format&fit=crop&w=900&q=85";
        public const string Tennis2 = "https://images.unsplash.com/photo-1622279457486-62dcc4a431d6?auto=format&fit=crop&w=900&q=85";
        public const string Fitness = "https://images.unsplash.com/photo-1517836357463-d25dfeac3438?auto=format&fit=crop&w=900&q=85";
        public const string Weights = "https://images.unsplash.com/photo-1581009146145-b5ef050c2e1e?auto=format&fit=crop&w=900&q=85";
        public const string Yoga = "https://images.unsplash.com/photo-1601925260368-ae2f83cf8b7f?auto=format&fit=crop&w=900&q=85";
        public const string Run = "https://images.unsplash.com/photo-1552674605-db6ffd4facb5?auto=format&fit=crop&w=900&q=85";
    }

    public static readonly List<string> Categories = new() { "Football", "Basketball", "Tennis", "Fitness" };

    public static readonly List<Product> Products = new()
    {
        P(1, "AeroStrike Match Ball", "Football", Photos.Football, 34.99m, 18, 184,
            "Size: 5; Material: PU leather; Weight: 430 g; Level: Match", oldPrice: 44.99m),
        P(2, "Velocity Pro Boots", "Football", Photos.Boots, 89.99m, 7, 132,
            "Surface: Firm ground; Upper: Knit mesh; Fit: Regular; Color: Volt / Black"),
        P(3, "Club Training Cones", "Football", Photos.Field, 19.99m, 32, 96,
            "Count: 20; Height: 5 cm; Material: Flexible PE; Bag: Included"),
        P(4, "Goalkeeper Grip Gloves", "Football", Photos.Football, 42.5m, 0, 78,
            "Cut: Negative; Palm: 4 mm latex; Closure: Elastic strap; Weather: All-weather"),
        P(5, "Precision Pop-up Goal", "Football", Photos.Field, 59.0m, 9, 54,
            "Width: 120 cm; Frame: Fiberglass; Setup: Instant; Bag: Included"),
        P(6, "Core Shin Guards", "Football", Photos.Boots, 17.99m, 24, 211,
            "Shell: PP; Lining: EVA foam; Fit: Anatomical; Size: M / L"),
        P(7, "Academy Team Jersey", "Football", Photos.Field, 29.99m, 15, 67,
            "Fabric: Recycled polyester; Fit: Athletic; Tech: Quick-dry; Size: XS–XL", hidden: true),
        P(8, "NovaGrip Indoor Ball", "Basketball", Photos.Basketball, 28.99m, 21, 247,
            "Size: 7; Cover: Composite; Surface: Indoor; Channels: Deep", oldPrice: 35.99m),
        P(9, "Skyline Outdoor Ball", "Basketball", Photos.Basketball2, 24.0m, 13, 163,
            "Size: 7; Cover: Rubber; Surface: Outdoor; Color: Orange"),
        P(10, "Court Vision Shoes", "Basketball", Photos.Basketball, 104.99m, 6, 91,
            "Cushioning: Air cell; Upper: Engineered mesh; Cut: Mid; Grip: Herringbone"),
        P(11, "Portable Hoop System", "Basketball", Photos.Basketball2, 189.0m, 0, 35,
            "Height: 2.3–3.05 m; Backboard: Polycarbonate; Base: Wheeled; Rim: 45 cm"),
        P(12, "Pro Shooting Sleeve", "Basketball", Photos.Basketball, 16.5m, 28, 176,
            "Fabric: Compression knit; UV: UPF 40; Length: Full; Size: S–XL"),
        P(13, "Coach Strategy Board", "Basketball", Photos.Basketball2, 31.99m, 11, 48,
            "Surface: Dry erase; Size: 40 × 25 cm; Magnets: Included; Sides: Double"),
        P(14, "Baseline Backpack", "Basketball", Photos.Basketball, 49.99m, 17, 88,
            "Volume: 28 L; Ball pocket: Yes; Laptop: 15 inch; Material: 600D poly", hidden: true),
        P(15, "Arc 100 Tennis Racket", "Tennis", Photos.Tennis, 119.0m, 8, 121,
            "Head: 100 in²; Weight: 285 g; Balance: 320 mm; Pattern: 16 × 19", oldPrice: 139.0m),
        P(16, "Championship Tennis Balls", "Tennis", Photos.Tennis2, 8.99m, 45, 392,
            "Count: 4 balls; Felt: Woven; Court: All court; Approval: ITF"),
        P(17, "CourtLite Tennis Shoes", "Tennis", Photos.Tennis, 79.99m, 10, 87,
            "Surface: All court; Upper: Mesh; Sole: Non-marking; Fit: Wide"),
        P(18, "Control Overgrip 3-Pack", "Tennis", Photos.Tennis2, 10.5m, 39, 306,
            "Count: 3; Feel: Tacky; Thickness: 0.6 mm; Color: White"),
        P(19, "Tour 6 Racket Bag", "Tennis", Photos.Tennis, 64.99m, 0, 58,
            "Capacity: 6 rackets; Compartments: 3; Thermal: Yes; Strap: Padded"),
        P(20, "Training Rebound Net", "Tennis", Photos.Tennis2, 94.0m, 5, 34,
            "Width: 2 m; Angle: Adjustable; Frame: Steel; Setup: Tool-free"),
        P(21, "Performance Wristbands", "Tennis", Photos.Tennis, 12.0m, 26, 144,
            "Count: 2; Fabric: Cotton blend; Width: 8 cm; Wash: Machine"),
        P(22, "Adjustable Dumbbell 20kg", "Fitness", Photos.Weights, 139.99m, 12, 202,
            "Range: 2–20 kg; Steps: 8; Handle: Knurled steel; Tray: Included", oldPrice: 169.99m),
        P(23, "Studio Yoga Mat", "Fitness", Photos.Yoga, 39.99m, 22, 331,
            "Thickness: 6 mm; Length: 183 cm; Material: Natural rubber; Grip: Dual texture"),
        P(24, "PowerLoop Bands Set", "Fitness", Photos.Fitness, 24.99m, 34, 289,
            "Levels: 5; Range: 5–45 kg; Material: Latex; Bag: Included"),
        P(25, "Core Kettlebell 12kg", "Fitness", Photos.Weights, 54.5m, 9, 168,
            "Weight: 12 kg; Material: Cast iron; Base: Flat; Finish: Powder coat"),
        P(26, "Smart Speed Rope", "Fitness", Photos.Run, 21.99m, 0, 222,
            "Length: Adjustable; Counter: Digital; Bearings: Steel; Handle: Non-slip"),
        P(27, "Foam Roller Pro", "Fitness", Photos.Yoga, 28.0m, 19, 195,
            "Length: 45 cm; Density: Medium-firm; Core: Hollow; Texture: Multi-zone"),
        P(28, "Balance Trainer Dome", "Fitness", Photos.Fitness, 84.99m, 7, 74,
            "Diameter: 58 cm; Limit: 150 kg; Bands: Included; Pump: Included")
    };

    // Short helper so each product fits in one call (same idea as p() in storeData.ts)
    private static Product P(int id, string name, string category, string image, decimal price,
        int stock, int unitsSold, string specs, bool hidden = false,
        decimal? oldPrice = null) => new()
    {
        Id = id,
        Name = name,
        Category = category,
        ImageUrl = image,
        BasePrice = oldPrice ?? price,
        SalePrice = oldPrice == null ? null : price,
        SaleStart = oldPrice == null ? null : DateTime.Today,
        SaleEnd = oldPrice == null ? null : DateTime.Today.AddDays(5),
        Stock = stock,
        UnitsSold = unitsSold,
        Specifications = specs,
        IsHidden = hidden,
        Description = $"Built for consistent performance, the {name} combines durable materials with an athlete-first design for training and game day."
    };
}
