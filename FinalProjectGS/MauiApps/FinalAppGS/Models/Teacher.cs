using SQLite;

namespace FinalAppGS.Models;

[Table("Teachers")]
public class Teacher
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    // המשתמש שברשימה האישית שלו נמצא המורה.
    [Indexed, NotNull]
    public int UserId { get; set; }

    [NotNull]
    public string Name { get; set; } = string.Empty;

    [NotNull]
    public string Subject { get; set; } = string.Empty;
}
