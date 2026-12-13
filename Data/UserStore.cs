using System.Collections.Concurrent;
using Microsoft.AspNetCore.Identity;
using Sportwow.Models;

namespace Sportwow.Data;

// Temporary users in memory (registered users disappear when the app restarts).
// Later this becomes a Users table in the database.
public static class UserStore
{
    private static readonly PasswordHasher<User> Hasher = new();
    private static readonly ConcurrentDictionary<string, User> Users = new(StringComparer.OrdinalIgnoreCase);

    static UserStore()
    {
        // Demo accounts for local testing only
        Add("Site", "Admin", "admin@sportwow.test", "Admin123!demo", "Admin");
        Add("Dana", "Levi", "customer@sportwow.test", "Customer123!demo", "Customer");
    }

    public static List<User> Customers() =>
        Users.Values.Where(u => u.Role == "Customer").OrderBy(u => u.FirstName).ToList();

    // Returns null if the email is already taken
    public static User? Add(string firstName, string lastName, string email, string password, string role = "Customer")
    {
        var user = new User { FirstName = firstName, LastName = lastName, Email = email.Trim(), Role = role };
        user.PasswordHash = Hasher.HashPassword(user, password);
        return Users.TryAdd(user.Email, user) ? user : null;
    }

    // Returns null if the email or password is wrong
    public static User? Validate(string email, string password)
    {
        if (!Users.TryGetValue(email.Trim(), out var user))
            return null;

        var result = Hasher.VerifyHashedPassword(user, user.PasswordHash, password);
        return result == PasswordVerificationResult.Failed ? null : user;
    }
}
