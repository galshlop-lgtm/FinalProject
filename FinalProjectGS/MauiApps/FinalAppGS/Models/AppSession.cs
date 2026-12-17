namespace FinalAppGS.Models;

public static class AppSession
{
    // כשאין משתמש מחובר, ההרשאות הן של אורח.
    public static User? CurrentUser { get; set; }
    public static UserRole CurrentRole => CurrentUser?.Role ?? UserRole.Guest;
    public static bool IsAdmin => CurrentUser?.IsAdmin == true;
}
