using SQLite;

namespace FinalAppGS;

public static class Constants
{
    // שם קובץ מסד הנתונים המקומי
    public const string DatabaseFilename = "Shpitz.db3";

    public const SQLiteOpenFlags Flags =
        SQLiteOpenFlags.ReadWrite |   // פתיחה לקריאה וכתיבה
        SQLiteOpenFlags.Create |      // יצירת הקובץ אוטומטית אם אינו קיים
        SQLiteOpenFlags.SharedCache;  // תמיכה בגישה מכמה תהליכונים

    // חיבור שם הקובץ לתיקיית הנתונים הפרטית של האפליקציה במכשיר
    public static string DatabasePath =>
        Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);
}
