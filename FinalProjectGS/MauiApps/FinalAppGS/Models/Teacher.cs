using SQLite;

namespace Models
{
    // מורה פרטי ברשימת המורים של משתמש
    [Table("Teachers")]
    public class Teacher
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        // המשתמש שהמורה נמצא ברשימה שלו (Users.Id). מפתח זר, ולכן מוגדר לו אינדקס
        [Indexed, NotNull]
        public int UserId { get; set; }

        [NotNull]
        public string Name { get; set; } = string.Empty;

        // המקצוע שהמורה מלמד
        [NotNull]
        public string Subject { get; set; } = string.Empty;
    }
}
