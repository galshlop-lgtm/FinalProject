using SQLite;

namespace FinalAppGS.Models;

public enum UserRole
{
    Guest = 0,
    Registered = 1,
    Admin = 2
}

[Table("Users")]
public class User
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Unique, NotNull]
    public string Username { get; set; } = string.Empty;

    [NotNull]
    public string PasswordHash { get; set; } = string.Empty;

    [NotNull]
    public string FullName { get; set; } = string.Empty;

    [NotNull]
    public string Email { get; set; } = string.Empty;

    [NotNull]
    public UserRole Role { get; set; } = UserRole.Registered;

    [Ignore]
    public bool IsAdmin => Role == UserRole.Admin;
}
