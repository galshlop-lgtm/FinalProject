using SQLite;

namespace Models
{
    // משתמש באפליקציה. כל שורה בטבלה Users היא חשבון אחד
    [Table("Users")]
    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Unique, NotNull]
        public string Username { get; set; } = string.Empty;

        [NotNull]
        public string Password { get; set; } = string.Empty;

        [Unique, NotNull]
        public string Email { get; set; } = string.Empty;

        // תפקיד המשתמש: Registered (רשום) או Admin (מנהל). אורח הוא מי שלא התחבר, ולכן לא נשמר בטבלה
        [NotNull]
        public string Role { get; set; } = "Registered";

        // האם מנהל חסם את המשתמש. משתמש חסום לא יכול להתחבר
        public bool IsBlocked { get; set; }

        // התפקיד בעברית, לתצוגה בלבד. לא נשמר בטבלה
        [Ignore]
        public string RoleText => Role == "Admin" ? "מנהל" : "משתמש רשום";
    }
}
