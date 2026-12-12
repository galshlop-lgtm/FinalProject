using SQLite;

namespace FinalAppGS.Models;

[Table("ReadingLists")]
public sealed class ReadingList
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull, Indexed(Name = "IX_ReadingLists_UserId")]
    public int UserId { get; set; }

    [NotNull]
    public string Name { get; set; } = string.Empty;
}
