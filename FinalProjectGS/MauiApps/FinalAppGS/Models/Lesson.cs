using SQLite;

namespace FinalAppGS.Models;

public enum LessonStatus
{
    Pending = 0,
    Confirmed = 1,
    Cancelled = 2
}

[Table("Lessons")]
public class Lesson
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed, NotNull]
    public int TeacherId { get; set; }

    [Indexed, NotNull]
    public DateTime StartsAt { get; set; }

    [NotNull]
    public LessonStatus Status { get; set; } = LessonStatus.Pending;
}
