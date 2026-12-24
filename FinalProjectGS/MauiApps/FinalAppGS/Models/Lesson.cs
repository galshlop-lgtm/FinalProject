using SQLite;

namespace Models
{
    // שיעור שנקבע עם מורה
    [Table("Lessons")]
    public class Lesson
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        // המורה שאיתו נקבע השיעור (Teachers.Id). מפתח זר, ולכן מוגדר לו אינדקס
        [Indexed, NotNull]
        public int TeacherId { get; set; }

        // תאריך ושעת השיעור
        [NotNull]
        public DateTime StartsAt { get; set; }

        // מצב השיעור: Pending (ממתין), Confirmed (אושר) או Cancelled (בוטל)
        [NotNull]
        public string Status { get; set; } = "Pending";

        // מצב השיעור בעברית, לתצוגה בלבד. לא נשמר בטבלה
        [Ignore]
        public string StatusText => Status == "Confirmed" ? "אושר" : Status == "Cancelled" ? "בוטל" : "ממתין";
    }
}
