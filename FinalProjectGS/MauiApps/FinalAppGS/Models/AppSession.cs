namespace Models
{
    // פרטי המשתמש המחובר כרגע, לגישה מכל מקום באפליקציה
    public static class AppSession
    {
        // המשתמש המחובר, או null אם אף אחד לא מחובר
        public static User? CurrentUser { get; set; }

        // האם המשתמש המחובר הוא מנהל
        public static bool IsAdmin => CurrentUser != null && CurrentUser.Role == "Admin";
    }
}
