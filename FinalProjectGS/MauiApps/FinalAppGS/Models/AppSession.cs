namespace Models
{
    // פרטי המשתמש המחובר כרגע ורמת ההרשאה שלו, לגישה מכל מקום באפליקציה
    public static class AppSession
    {
        private static User? _currentUser;

        // אירוע שמודיע שהמשתמש המחובר התחלף, כדי שהתפריט יתעדכן
        public static event Action? SessionChanged;

        // המשתמש המחובר, או null אם אף אחד לא מחובר
        public static User? CurrentUser
        {
            get => _currentUser;
            set
            {
                _currentUser = value;
                SessionChanged?.Invoke();
            }
        }

        // אורח: אף אחד לא מחובר
        public static bool IsGuest => CurrentUser == null;

        // משתמש מחובר: רשום או מנהל
        public static bool IsLoggedIn => CurrentUser != null;

        // האם המשתמש המחובר הוא מנהל
        public static bool IsAdmin => CurrentUser != null && CurrentUser.Role == "Admin";
    }
}
