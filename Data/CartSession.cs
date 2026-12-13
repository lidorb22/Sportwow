using System.Text.Json;
using Sportwow.Models;

namespace Sportwow.Data;

// Keeps the cart in the Session. Only product id and quantity are saved,
// so prices are always taken from the store data on the server.
public static class CartSession
{
    private const string Key = "cart";

    public static Dictionary<int, int> Read(ISession session)
    {
        var json = session.GetString(Key);
        return json == null ? new() : JsonSerializer.Deserialize<Dictionary<int, int>>(json) ?? new();
    }

    public static void Save(ISession session, Dictionary<int, int> cart) =>
        session.SetString(Key, JsonSerializer.Serialize(cart));

    public static List<CartLine> GetLines(ISession session)
    {
        var lines = new List<CartLine>();
        foreach (var (id, quantity) in Read(session))
        {
            var product = StoreData.Products.FirstOrDefault(p => p.Id == id && !p.IsHidden);
            if (product != null)
                lines.Add(new CartLine { Product = product, Quantity = quantity });
        }
        return lines;
    }
}