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

        #region הפרופיל האישי (משתמש מחובר, רק על החשבון שלו)

        // עדכון שם המשתמש והאימייל. מחזירה false אם אין הרשאה או שהפרטים תפוסים אצל משתמש אחר
        public async Task<bool> UpdateUserDetailsAsync(int userId, string username, string email)
        {
            if (!IsCurrentUser(userId))
                return false;

            await InitializeAsync();
            var takenCount = await _connection!.Table<User>()
                                               .Where(u => u.Id != userId
                                                        && (u.Username.ToLower() == username.ToLower()
                                                         || u.Email == email))
                                               .CountAsync();
            if (takenCount > 0)
                return false;

            var user = await GetUserByIdAsync(userId);
            if (user == null)
                return false;

            user.Username = username;
            user.Email = email;
            return await _connection!.UpdateAsync(user) > 0;
        }

        // שינוי סיסמה. מחזירה false אם אין הרשאה או שהסיסמה הנוכחית שגויה
        public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
        {
            if (!IsCurrentUser(userId))
                return false;

            await InitializeAsync();
            var user = await GetUserByIdAsync(userId);
            if (user == null || user.Password != currentPassword)
                return false;

            user.Password = newPassword;
            return await _connection!.UpdateAsync(user) > 0;
        }

        #endregion

        #region ניהול משתמשים (מנהל בלבד)

        // שליפת כל המשתמשים. מי שאינו מנהל מקבל רשימה ריקה
        public async Task<List<User>> GetAllUsersAsync()
        {
            if (!AppSession.IsAdmin)
                return new List<User>();

            await InitializeAsync();
            return await _connection!.Table<User>()
                                     .OrderBy(u => u.Username)
                                     .ToListAsync();
        }

        // הוספה או הסרה של הרשאת מנהל
        public async Task<bool> UpdateUserRoleAsync(int userId, string role)
        {
            if (!CanManageUser(userId))
                return false;

            await InitializeAsync();
            var user = await GetUserByIdAsync(userId);
            if (user == null)
                return false;

            user.Role = role;
            return await _connection!.UpdateAsync(user) > 0;
        }

        // חסימה או ביטול חסימה של משתמש
        public async Task<bool> SetUserBlockedAsync(int userId, bool isBlocked)
        {
            if (!CanManageUser(userId))
                return false;

            await InitializeAsync();
            var user = await GetUserByIdAsync(userId);
            if (user == null)
                return false;

            user.IsBlocked = isBlocked;
            return await _connection!.UpdateAsync(user) > 0;
        }

        // מחיקת משתמש יחד עם המורים והשיעורים שלו
        public async Task<bool> DeleteUserAsync(int userId)
        {
            if (!CanManageUser(userId))
                return false;

            var teachers = await GetTeachersAsync(userId);
            foreach (var teacher in teachers)
                await DeleteTeacherAsync(teacher);

            return await _connection!.DeleteAsync<User>(userId) > 0;
        }

        #endregion

        #region בדיקות הרשאה

        // האם זה החשבון של המשתמש המחובר
        private static bool IsCurrentUser(int userId)
        {
            return AppSession.CurrentUser != null && AppSession.CurrentUser.Id == userId;
        }

        // מנהל מנהל את כל המשתמשים חוץ מעצמו, ולכן תמיד נשאר לפחות מנהל אחד
        private static bool CanManageUser(int userId)
        {
            return AppSession.IsAdmin && !IsCurrentUser(userId);
        }

        private async Task<User> GetUserByIdAsync(int id)
        {
            return await _connection!.Table<User>()
                                     .Where(u => u.Id == id)
                                     .FirstOrDefaultAsync();
        }

        #endregion

        #region פעולות מורים (Teachers CRUD), משתמש מחובר

        public async Task<List<Teacher>> GetTeachersAsync(int userId)
        {
            if (!AppSession.IsLoggedIn)
                return new List<Teacher>();

            await InitializeAsync();
            return await _connection!.Table<Teacher>()
                                     .Where(t => t.UserId == userId)
                                     .OrderBy(t => t.Name)
                                     .ToListAsync();
        }

        public async Task<Teacher> GetTeacherByIdAsync(int id)
        {
            if (!AppSession.IsLoggedIn)
                return null!;

            await InitializeAsync();
            return await _connection!.Table<Teacher>()
                                     .Where(t => t.Id == id)
                                     .FirstOrDefaultAsync();
        }

        public async Task<int> SaveTeacherAsync(Teacher teacher)
        {
            if (!AppSession.IsLoggedIn)
                return 0;

            await InitializeAsync();
            if (teacher.Id != 0)
                return await _connection!.UpdateAsync(teacher); // רשומה קיימת: עדכון
            else
                return await _connection!.InsertAsync(teacher); // רשומה חדשה: הוספה
        }

        public async Task<int> DeleteTeacherAsync(Teacher teacher)
        {
            if (!AppSession.IsLoggedIn)
                return 0;

            await InitializeAsync();
            // מחיקת כל השיעורים של המורה לפני מחיקת המורה עצמו (Cascade Delete)
            await _connection!.Table<Lesson>()
                              .Where(l => l.TeacherId == teacher.Id)
                              .DeleteAsync();

            return await _connection!.DeleteAsync(teacher);
        }

        #endregion

        #region פעולות שיעורים (Lessons CRUD), משתמש מחובר

        public async Task<List<Lesson>> GetLessonsByTeacherAsync(int teacherId)
        {
            if (!AppSession.IsLoggedIn)
                return new List<Lesson>();

            await InitializeAsync();
            return await _connection!.Table<Lesson>()
                                     .Where(l => l.TeacherId == teacherId)
                                     .OrderBy(l => l.StartsAt)
                                     .ToListAsync();
        }

        public async Task<Lesson> GetLessonByIdAsync(int id)
        {
            if (!AppSession.IsLoggedIn)
                return null!;

            await InitializeAsync();
            return await _connection!.Table<Lesson>()
                                     .Where(l => l.Id == id)
                                     .FirstOrDefaultAsync();
        }

        public async Task<int> SaveLessonAsync(Lesson lesson)
        {
            if (!AppSession.IsLoggedIn)
                return 0;

            await InitializeAsync();
            if (lesson.Id != 0)
                return await _connection!.UpdateAsync(lesson); // רשומה קיימת: עדכון
            else
                return await _connection!.InsertAsync(lesson); // רשומה חדשה: הוספה
        }

        public async Task<int> DeleteLessonAsync(Lesson lesson)
        {
            if (!AppSession.IsLoggedIn)
                return 0;

            await InitializeAsync();
            return await _connection!.DeleteAsync(lesson);
        }

        #endregion
    }
}
