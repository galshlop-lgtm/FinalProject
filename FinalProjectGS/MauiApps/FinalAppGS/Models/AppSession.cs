namespace FinalAppGS.Models;

public sealed class AppSession
{
    public int? UserId { get; private set; }
    public string? DisplayName { get; private set; }
    public UserRole Role { get; private set; } = UserRole.Guest;
    public bool IsAdmin => Role == UserRole.Admin;

    public void SignIn(User authenticatedUser)
    {
        if (authenticatedUser.Id <= 0 ||
            authenticatedUser.Role is not (UserRole.Registered or UserRole.Admin))
        {
            throw new ArgumentException("A stored account with a valid role is required.", nameof(authenticatedUser));
        }

        UserId = authenticatedUser.Id;
        DisplayName = authenticatedUser.FullName;
        Role = authenticatedUser.Role;
    }

    public void SignOut()
    {
        UserId = null;
        DisplayName = null;
        Role = UserRole.Guest;
    }
}
