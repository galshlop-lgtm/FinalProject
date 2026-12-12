using SQLite;

namespace FinalAppGS.Models;

[Table("Books")]
public sealed class Book
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull, Indexed(Name = "IX_Books_ReadingListId")]
    public int ReadingListId { get; set; }

    [NotNull]
    public string Title { get; set; } = string.Empty;

    [NotNull]
    public string Author { get; set; } = string.Empty;

    [NotNull]
    public bool IsRead { get; set; }
}
