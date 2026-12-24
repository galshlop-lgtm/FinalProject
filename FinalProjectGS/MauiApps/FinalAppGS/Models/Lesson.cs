using SQLite;

namespace Models
{
    // שיעור שנקבע עם מורה
    [Table("Lessons")]
    public class Lesson
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        // המורה שאיתו נקבע השיעור (Teachers.Id)
        [NotNull]
        public int TeacherId { get; set; }

        // תאריך ושעת השיעור
        [NotNull]
        public DateTime StartsAt { get; set; }

        // מצב השיעור: Pending (ממתין), Confirmed (אושר) או Cancelled (בוטל)
        [NotNull]
        public string Status { get; set; } = "Pending";
    }
}
