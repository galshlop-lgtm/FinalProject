using FinalAppGS;
using Models;
using SQLite;

namespace Services
{
    // מימוש שירות בסיס הנתונים ב-SQLite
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

        // אתחול עצל (Lazy Initialization): יצירת החיבור והטבלאות רק בפנייה הראשונה
        public async Task InitializeAsync()
        {
            if (_connection != null)
                return;

            // יצירת החיבור האסינכרוני לקובץ במכשיר
            _connection = new SQLiteAsyncConnection(_databasePath, _flags);

            // יצירת הטבלאות לפי המודלים. טבלה שכבר קיימת לא נמחקת
            await _connection.CreateTableAsync<User>();
            await _connection.CreateTableAsync<Teacher>();
            await _connection.CreateTableAsync<Lesson>();

            // הכנסת נתוני פתיחה אם מסד הנתונים ריק
            await SeedInitialDataAsync();
        }

        private async Task SeedInitialDataAsync()
        {
            var count = await _connection!.Table<User>().CountAsync();
            if (count == 0)
            {
                var admin = new User
                {
                    Username = "admin",
                    Password = "123", // סיסמה פשוטה לצורך הלימוד בלבד
                    Email = "admin@shpitz.com",
                    Role = "Admin"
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
                    StartsAt = DateTime.Today.AddDays(1).AddHours(16)
                });
            }
        }

        #region פעולות משתמש (Login / Register)

        // שליפת משתמש לפי שם משתמש
        public async Task<User> GetUserAsync(string username)
        {
            await InitializeAsync();
            return await _connection!.Table<User>()
                                     .Where(u => u.Username.ToLower() == username.ToLower())
                                     .FirstOrDefaultAsync();
        }

        // מחזירה את המשתמש רק אם שם המשתמש והסיסמה תואמים, אחרת null
        public async Task<User> ValidateUserAsync(string username, string password)
        {
            await InitializeAsync();
            return await _connection!.Table<User>()
                                     .Where(u => u.Username.ToLower() == username.ToLower()
                                              && u.Password == password)
                                     .FirstOrDefaultAsync();
        }

        // בדיקה האם שם המשתמש כבר תפוס
        public async Task<bool> DoesUserExistAsync(string username)
        {
            await InitializeAsync();
            var count = await _connection!.Table<User>()
                                          .Where(u => u.Username.ToLower() == username.ToLower())
                                          .CountAsync();
            return count > 0;
        }

        // רישום משתמש חדש. מחזירה false אם שם המשתמש או האימייל תפוסים
        public async Task<bool> RegisterUserAsync(User user)
        {
            await InitializeAsync();

            // בדיקה מקדימה למניעת כפילות ושגיאת [Unique]
            bool exists = await DoesUserExistAsync(user.Username);
            if (exists)
                return false;

            // גם Email מוגדר [Unique] במודל, ולכן בודקים גם אותו
            var emailCount = await _connection!.Table<User>()
                                               .Where(u => u.Email == user.Email)
                                               .CountAsync();
            if (emailCount > 0)
                return false;

            var result = await _connection!.InsertAsync(user);
            return result > 0;
        }

        #endregion

        #region פעולות מורים (Teachers CRUD)

        public async Task<List<Teacher>> GetTeachersAsync(int userId)
        {
            await InitializeAsync();
            return await _connection!.Table<Teacher>()
                                     .Where(t => t.UserId == userId)
                                     .OrderBy(t => t.Name)
                                     .ToListAsync();
        }

        public async Task<Teacher> GetTeacherByIdAsync(int id)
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
                return await _connection!.UpdateAsync(teacher); // רשומה קיימת: עדכון
            else
                return await _connection!.InsertAsync(teacher); // רשומה חדשה: הוספה
        }

        public async Task<int> DeleteTeacherAsync(Teacher teacher)
        {
            await InitializeAsync();
            // מחיקת כל השיעורים של המורה לפני מחיקת המורה עצמו (Cascade Delete)
            await _connection!.Table<Lesson>()
                              .Where(l => l.TeacherId == teacher.Id)
                              .DeleteAsync();

            return await _connection!.DeleteAsync(teacher);
        }

        #endregion

        #region פעולות שיעורים (Lessons CRUD)

        public async Task<List<Lesson>> GetLessonsByTeacherAsync(int teacherId)
        {
            await InitializeAsync();
            return await _connection!.Table<Lesson>()
                                     .Where(l => l.TeacherId == teacherId)
                                     .OrderBy(l => l.StartsAt)
                                     .ToListAsync();
        }

        public async Task<Lesson> GetLessonByIdAsync(int id)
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
                return await _connection!.UpdateAsync(lesson); // רשומה קיימת: עדכון
            else
                return await _connection!.InsertAsync(lesson); // רשומה חדשה: הוספה
        }

        public async Task<int> DeleteLessonAsync(Lesson lesson)
        {
            await InitializeAsync();
            return await _connection!.DeleteAsync(lesson);
        }

        #endregion
    }
}
