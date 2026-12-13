namespace Sportwow.Models;

public class User
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";   // never the password itself
    public string Role { get; set; } = "Customer";   // "Customer" or "Admin"
}