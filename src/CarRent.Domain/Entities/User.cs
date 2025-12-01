namespace CarRent.Domain.Entities;

public class User
{
    public int Id { get; private set; }
    public string Username { get; private set; } = default!;
    public string Email { get; private set; } = default!;
    public string PasswordHash { get; private set; } = default!;
    public string Role { get; private set; } = default!; // "Admin" or "User"
    public DateTime CreatedAt { get; private set; }

    private User() { }

    public static User Create(string username, string email, string passwordHash, string role = "User")
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username cannot be empty.");
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty.");
        if (!email.Contains("@"))
            throw new ArgumentException("Invalid email format.");
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Password hash cannot be empty.");
        if (role != "Admin" && role != "User")
            throw new ArgumentException("Role must be either 'Admin' or 'User'.");

        return new User
        {
            Username = username,
            Email = email,
            PasswordHash = passwordHash,
            Role = role,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void UpdateProfile(string username, string email)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username cannot be empty.");
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty.");
        if (!email.Contains("@"))
            throw new ArgumentException("Invalid email format.");

        Username = username;
        Email = email;
    }

    public void UpdatePassword(string newPasswordHash)
    {
        if (string.IsNullOrWhiteSpace(newPasswordHash))
            throw new ArgumentException("Password hash cannot be empty.");

        PasswordHash = newPasswordHash;
    }

    public void NormalizeRole()
    {
        if (string.IsNullOrWhiteSpace(Role))
        {
            Role = "User";
            return;
        }

        var trimmed = Role.Trim();
        if (trimmed.Equals("admin", StringComparison.OrdinalIgnoreCase))
        {
            Role = "Admin";
        }
        else if (trimmed.Equals("user", StringComparison.OrdinalIgnoreCase))
        {
            Role = "User";
        }
        else
        {
            Role = trimmed;
        }
    }
}
