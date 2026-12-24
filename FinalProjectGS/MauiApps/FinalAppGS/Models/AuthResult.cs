namespace Models
{
    // תוצאת ההתחברות: האם הצליחה, הודעת שגיאה והמשתמש שאומת. מודל עזר שלא נשמר בטבלה
    public class AuthResult
    {
        public bool IsSuccess { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
        public User? AuthenticatedUser { get; set; }
    }
}
