using System.Security.Cryptography;
using System.Text;
using FinalAppGS.Models;
using SQLite;

namespace FinalAppGS.Services;

public class SQLiteDatabaseService : IDatabaseService
{
    private SQLiteAsyncConnection? _connection;
    private readonly string _databasePath;
    private readonly SQLiteOpenFlags _flags;

    public SQLiteDatabaseService() : this(Constants.DatabasePath, Constants.Flags)
    {
    }

    public SQLiteDatabaseService(string databasePath, SQLiteOpenFlags flags = Constants.Flags)
    {
        _databasePath = databasePath;
        _flags = flags;
    }

    // אתחול עצל: יצירת החיבור והטבלאות רק בפנייה הראשונה
    public async Task InitializeAsync()
    {
        if (_connection != null)
            return;

        _connection = new SQLiteAsyncConnection(_databasePath, _flags);

        // יצירת הטבלאות לפי המודלים (אם כבר קיימות - לא נמחק מידע)
        await _connection.CreateTableAsync<User>();
        await _connection.CreateTableAsync<Teacher>();
        await _connection.CreateTableAsync<Lesson>();

        await SeedInitialDataAsync();
    }

    // הכנסת נתוני פתיחה כשמסד הנתונים ריק (הרצה ראשונה)
    private async Task SeedInitialDataAsync()
    {
        if (await _connection!.Table<User>().CountAsync() > 0)
            return;

        var admin = new User
        {
            Username = "admin",
            PasswordHash = HashPassword("123"),
            FullName = "מנהל המערכת",
            Email = "admin@shpitz.com",
            Role = UserRole.Admin
        };
        await _connection.InsertAsync(admin);

        var teacher = new Teacher
        {
            UserId = admin.Id,
            Name = "דנה כהן",
            Subject = "מתמטיקה"
        };
        await _connection.InsertAsync(teacher);

        await _connection.InsertAsync(new Lesson
        {
            TeacherId = teacher.Id,
            StartsAt = DateTime.Today.AddDays(1).AddHours(16),
            Status = LessonStatus.Pending
        });
    }

    // הסיסמה נשמרת כגיבוב SHA-256 ולא כטקסט גלוי
    private static string HashPassword(string password)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }

    #region משתמשים

    public async Task<User?> GetUserAsync(string username)
    {
        await InitializeAsync();
        string name = username.Trim().ToLower();
        return await _connection!.Table<User>()
            .Where(u => u.Username.ToLower() == name)
            .FirstOrDefaultAsync();
    }

    public async Task<User?> ValidateUserAsync(string username, string password)
    {
        await InitializeAsync();
        string name = username.Trim().ToLower();
        string hash = HashPassword(password);
        return await _connection!.Table<User>()
            .Where(u => u.Username.ToLower() == name && u.PasswordHash == hash)
            .FirstOrDefaultAsync();
    }

    public async Task<bool> DoesUserExistAsync(string username)
    {
        await InitializeAsync();
        string name = username.Trim().ToLower();
        int count = await _connection!.Table<User>()
            .Where(u => u.Username.ToLower() == name)
            .CountAsync();
        return count > 0;
    }

    public async Task<bool> RegisterUserAsync(User user, string password)
    {
        await InitializeAsync();

        // בדיקה מקדימה למניעת כפילות ושגיאת [Unique]
        if (await DoesUserExistAsync(user.Username))
            return false;

        user.PasswordHash = HashPassword(password);
        user.Role = UserRole.Registered;
        int result = await _connection!.InsertAsync(user);
        return result > 0;
    }

    #endregion

    #region מורים

    public async Task<List<Teacher>> GetTeachersAsync(int userId)
    {
        await InitializeAsync();
        return await _connection!.Table<Teacher>()
            .Where(t => t.UserId == userId)
            .OrderBy(t => t.Name)
            .ToListAsync();
    }

    public async Task<Teacher?> GetTeacherByIdAsync(int id)
    {
        await InitializeAsync();
        return await _connection!.Table<Teacher>()
            .Where(t => t.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task<int> SaveTeacherAsync(Teacher teacher)
    {
        await InitializeAsync();
        if (teacher.Id != 0)
            return await _connection!.UpdateAsync(teacher);  // רשומה קיימת -> עדכון
        return await _connection!.InsertAsync(teacher);      // רשומה חדשה -> הוספה
    }

    public async Task<int> DeleteTeacherAsync(Teacher teacher)
    {
        await InitializeAsync();
        // מחיקת השיעורים של המורה לפני מחיקת המורה עצמו
        await _connection!.Table<Lesson>()
            .Where(l => l.TeacherId == teacher.Id)
            .DeleteAsync();
        return await _connection!.DeleteAsync(teacher);
    }

    #endregion

    #region שיעורים

    public async Task<List<Lesson>> GetLessonsByTeacherAsync(int teacherId)
    {
        await InitializeAsync();
        return await _connection!.Table<Lesson>()
            .Where(l => l.TeacherId == teacherId)
            .OrderBy(l => l.StartsAt)
            .ToListAsync();
    }

    public async Task<Lesson?> GetLessonByIdAsync(int id)
    {
        await InitializeAsync();
        return await _connection!.Table<Lesson>()
            .Where(l => l.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task<int> SaveLessonAsync(Lesson lesson)
    {
        await InitializeAsync();
        if (lesson.Id != 0)
            return await _connection!.UpdateAsync(lesson);
        return await _connection!.InsertAsync(lesson);
    }

    public async Task<int> DeleteLessonAsync(Lesson lesson)
    {
        await InitializeAsync();
        return await _connection!.DeleteAsync(lesson);
    }

    #endregion
}
