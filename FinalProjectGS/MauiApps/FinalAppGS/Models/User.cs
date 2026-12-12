using SQLite;

namespace FinalAppGS.Models;

[Table("Users")]
public sealed class User
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull, Indexed(Name = "UX_Users_Username", Unique = true)]
    public string Username { get; set; } = string.Empty;

    [NotNull]
    public string FullName { get; set; } = string.Empty;

    [NotNull]
    public string Email { get; set; } = string.Empty;

    [NotNull]
    public string PasswordHash { get; set; } = string.Empty;

    [NotNull]
    public UserRole Role { get; set; } = UserRole.Registered;
}
