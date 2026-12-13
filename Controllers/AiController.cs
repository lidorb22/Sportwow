using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Sportwow.Data;
using Sportwow.Models;

namespace Sportwow.Controllers;

public record AiRequest(string? Question);

public class AiController : Controller
{
    // POST /Ai/Ask  (gets JSON, returns JSON)
    // MOCK answers for now. Later the call to the real AI API goes here.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Ask([FromBody] AiRequest request)
    {
        var question = request.Question?.Trim().ToLower() ?? "";

        if (question == "")
            return BadRequest(new { message = "Please type a question." });

        await Task.Delay(700); // pretend the AI is thinking

        if (question.Contains("error"))
            return StatusCode(503, new { message = "The AI service is unavailable. You can keep shopping." });

        if (question.Contains("compare"))
            return Json(Compare(15, 17));

        return Json(Recommend(question));
    }

    private static object Recommend(string question)
    {
        var budget = Regex.Match(question, @"under\s*\$?(\d{1,6})");
        var words = question.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                            .Where(w => w.Length > 3).ToList();

        var products = StoreData.Products
            .Where(p => !p.IsHidden && p.Stock > 0)
            .Where(p => question.Contains(p.Category.ToLower())
                     || words.Any(w => p.Name.Contains(w, StringComparison.OrdinalIgnoreCase)))
            .Where(p => !budget.Success || p.Price <= decimal.Parse(budget.Groups[1].Value))
            .OrderByDescending(p => p.UnitsSold)
            .Take(3)                       // at most three recommendations
            .Select(p => new
            {
                p.Id, p.Name, p.Price, p.Stock, p.ImageUrl, p.Specifications
            })
            .ToList();

        var message = products.Count > 0
            ? "Here are my top in-stock picks:"
            : "No suitable products were found.";

        return new { message, products };
    }

    private static object Compare(int firstId, int secondId)
    {
        var a = StoreData.Products.FirstOrDefault(p => p.Id == firstId && !p.IsHidden);
        var b = StoreData.Products.FirstOrDefault(p => p.Id == secondId && !p.IsHidden);
        if (a == null || b == null)
            return new { message = "One of these products is not available." };
        var specsA = ParseSpecs(a);
        var specsB = ParseSpecs(b);

        var rows = new List<object>
        {
            new { label = "Price", a = $"${a.Price:0.00}", b = $"${b.Price:0.00}" },
            new { label = "Stock", a = a.Stock.ToString(), b = b.Stock.ToString() }
        };

        foreach (var key in specsA.Keys.Union(specsB.Keys))
        {
            rows.Add(new
            {
                label = key,
                a = specsA.GetValueOrDefault(key, "Not available"),
                b = specsB.GetValueOrDefault(key, "Not available")
            });
        }

        return new { message = "Quick comparison", comparison = new { names = new[] { a.Name, b.Name }, rows } };
    }

    private static Dictionary<string, string> ParseSpecs(Product product) =>
        product.Specifications.Split(';', StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.Split(':', 2, StringSplitOptions.TrimEntries))
            .Where(s => s.Length == 2)
            .ToDictionary(s => s[0], s => s[1]);
}
